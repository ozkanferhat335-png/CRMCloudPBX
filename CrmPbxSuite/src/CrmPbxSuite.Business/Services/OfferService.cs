using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;
using CrmPbxSuite.Core.Entities;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.Data.Repositories;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace CrmPbxSuite.Business.Services
{
    public class OfferService : IOfferService
    {
        private readonly OfferRepository _offerRepository;
        private readonly SettingRepository _settingRepository;
        private readonly IAuthService _authService;

        public OfferService(OfferRepository offerRepository,
            SettingRepository settingRepository, IAuthService authService)
        {
            _offerRepository = offerRepository;
            _settingRepository = settingRepository;
            _authService = authService;
        }

        public int Create(Offer offer)
        {
            var currentUser = _authService.GetCurrentUser();
            offer.CreatedByUserId = currentUser?.Id;
            offer.PreparedByUserId = currentUser?.Id ?? 1;
            offer.PreparedByUserName = currentUser?.FullName;
            if (string.IsNullOrEmpty(offer.OfferNumber))
                offer.OfferNumber = GenerateOfferNumber();
            CalculateTotals(offer);
            return _offerRepository.Add(offer);
        }

        public void Update(Offer offer)
        {
            offer.UpdatedByUserId = _authService.GetCurrentUser()?.Id;
            CalculateTotals(offer);
            _offerRepository.Update(offer);
        }

        public void Delete(int id) => _offerRepository.SoftDelete(id);

        public Offer GetById(int id) => _offerRepository.GetById(id);

        public Offer GetWithItems(int id) => _offerRepository.GetWithItems(id);

        public IEnumerable<Offer> GetByCustomer(int customerId) =>
            _offerRepository.GetByCustomer(customerId);

        public IEnumerable<Offer> GetByDateRange(DateTime start, DateTime end) =>
            _offerRepository.GetByDateRange(start, end);

        public string GenerateOfferNumber() => _offerRepository.GenerateOfferNumber();

        public void CalculateTotals(Offer offer)
        {
            offer.SubTotal = 0;
            offer.TaxAmount = 0;

            foreach (var item in offer.Items)
            {
                var baseAmount = item.Quantity * item.UnitPrice;
                var discountAmount = baseAmount * (item.DiscountPercent / 100);
                var afterDiscount = baseAmount - discountAmount;
                var taxAmount = afterDiscount * (item.TaxRate / 100);
                item.LineTotal = afterDiscount + taxAmount;
                offer.SubTotal += afterDiscount;
                offer.TaxAmount += taxAmount;
            }

            offer.TotalAmount = offer.SubTotal + offer.TaxAmount - offer.DiscountAmount;
        }

        public byte[] GeneratePdf(int offerId)
        {
            var offer = _offerRepository.GetWithItems(offerId);
            if (offer == null) throw new Exception("Teklif bulunamadı.");

            var companyName = _settingRepository.GetValue("CompanyName", "Şirket Adı");
            var companyPhone = _settingRepository.GetValue("CompanyPhone", "");
            var companyEmail = _settingRepository.GetValue("CompanyEmail", "");
            var companyAddress = _settingRepository.GetValue("CompanyAddress", "");

            using (var ms = new MemoryStream())
            {
                var doc = new Document(PageSize.A4, 40, 40, 60, 60);
                var writer = PdfWriter.GetInstance(doc, ms);
                doc.Open();

                // Fonts
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.DARK_GRAY);
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE);
                var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 9, BaseColor.BLACK);
                var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9, BaseColor.BLACK);
                var smallFont = FontFactory.GetFont(FontFactory.HELVETICA, 8, BaseColor.GRAY);

                // Header
                var headerTable = new PdfPTable(2) { WidthPercentage = 100 };
                headerTable.SetWidths(new float[] { 60, 40 });

                var companyCell = new PdfPCell(new Phrase(companyName, titleFont))
                { Border = 0, PaddingBottom = 5 };
                headerTable.AddCell(companyCell);

                var offerTitleCell = new PdfPCell(new Phrase("TEKLİF", titleFont))
                { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT, PaddingBottom = 5 };
                headerTable.AddCell(offerTitleCell);

                var companyInfoCell = new PdfPCell(new Phrase($"{companyAddress}\nTel: {companyPhone}\nE-posta: {companyEmail}", smallFont))
                { Border = 0 };
                headerTable.AddCell(companyInfoCell);

                var offerInfoCell = new PdfPCell(new Phrase(
                    $"Teklif No: {offer.OfferNumber}\nTarih: {offer.OfferDate:dd.MM.yyyy}\nGeçerlilik: {offer.ValidUntil:dd.MM.yyyy}", normalFont))
                { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT };
                headerTable.AddCell(offerInfoCell);

                doc.Add(headerTable);
                doc.Add(new Paragraph(" "));

                // Separator
                var separator = new LineSeparator(1f, 100f, BaseColor.LIGHT_GRAY, Element.ALIGN_CENTER, -1);
                doc.Add(new Chunk(separator));
                doc.Add(new Paragraph(" "));

                // Customer info
                var customerTable = new PdfPTable(2) { WidthPercentage = 100 };
                customerTable.SetWidths(new float[] { 50, 50 });

                var toCell = new PdfPCell(new Phrase("Sayın:", boldFont)) { Border = 0 };
                customerTable.AddCell(toCell);
                customerTable.AddCell(new PdfPCell(new Phrase("")) { Border = 0 });

                var custNameCell = new PdfPCell(new Phrase(offer.CustomerName, boldFont)) { Border = 0 };
                customerTable.AddCell(custNameCell);
                customerTable.AddCell(new PdfPCell(new Phrase("")) { Border = 0 });

                if (!string.IsNullOrEmpty(offer.CustomerAddress))
                {
                    var custAddrCell = new PdfPCell(new Phrase(offer.CustomerAddress, normalFont)) { Border = 0 };
                    customerTable.AddCell(custAddrCell);
                    customerTable.AddCell(new PdfPCell(new Phrase("")) { Border = 0 });
                }

                doc.Add(customerTable);
                doc.Add(new Paragraph(" "));

                // Items table
                var itemsTable = new PdfPTable(6) { WidthPercentage = 100 };
                itemsTable.SetWidths(new float[] { 5, 35, 10, 15, 10, 15 });

                // Table header
                var headerBg = new BaseColor(52, 73, 94);
                string[] headers = { "#", "Ürün/Hizmet", "Miktar", "Birim Fiyat", "KDV%", "Toplam" };
                foreach (var h in headers)
                {
                    var cell = new PdfPCell(new Phrase(h, headerFont))
                    {
                        BackgroundColor = headerBg,
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Padding = 6
                    };
                    itemsTable.AddCell(cell);
                }

                // Items
                int rowNum = 1;
                var altBg = new BaseColor(245, 245, 245);
                foreach (var item in offer.Items)
                {
                    var bg = rowNum % 2 == 0 ? altBg : BaseColor.WHITE;
                    AddItemCell(itemsTable, rowNum.ToString(), normalFont, bg, Element.ALIGN_CENTER);
                    AddItemCell(itemsTable, item.ProductName + (string.IsNullOrEmpty(item.Description) ? "" : $"\n{item.Description}"), normalFont, bg, Element.ALIGN_LEFT);
                    AddItemCell(itemsTable, $"{item.Quantity:N2} {item.Unit}", normalFont, bg, Element.ALIGN_CENTER);
                    AddItemCell(itemsTable, $"{item.UnitPrice:N2} {offer.Currency}", normalFont, bg, Element.ALIGN_RIGHT);
                    AddItemCell(itemsTable, $"%{item.TaxRate:N0}", normalFont, bg, Element.ALIGN_CENTER);
                    AddItemCell(itemsTable, $"{item.LineTotal:N2} {offer.Currency}", boldFont, bg, Element.ALIGN_RIGHT);
                    rowNum++;
                }

                doc.Add(itemsTable);
                doc.Add(new Paragraph(" "));

                // Totals
                var totalsTable = new PdfPTable(2) { WidthPercentage = 50, HorizontalAlignment = Element.ALIGN_RIGHT };
                totalsTable.SetWidths(new float[] { 50, 50 });

                AddTotalRow(totalsTable, "Ara Toplam:", $"{offer.SubTotal:N2} {offer.Currency}", normalFont, boldFont);
                if (offer.DiscountAmount > 0)
                    AddTotalRow(totalsTable, "İndirim:", $"-{offer.DiscountAmount:N2} {offer.Currency}", normalFont, boldFont);
                AddTotalRow(totalsTable, $"KDV (%{offer.TaxRate:N0}):", $"{offer.TaxAmount:N2} {offer.Currency}", normalFont, boldFont);

                // Grand total row
                var gtLabelCell = new PdfPCell(new Phrase("GENEL TOPLAM:", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, BaseColor.WHITE)))
                { BackgroundColor = headerBg, Padding = 6, HorizontalAlignment = Element.ALIGN_RIGHT };
                var gtValueCell = new PdfPCell(new Phrase($"{offer.TotalAmount:N2} {offer.Currency}", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, BaseColor.WHITE)))
                { BackgroundColor = headerBg, Padding = 6, HorizontalAlignment = Element.ALIGN_RIGHT };
                totalsTable.AddCell(gtLabelCell);
                totalsTable.AddCell(gtValueCell);

                doc.Add(totalsTable);

                // Notes
                if (!string.IsNullOrEmpty(offer.Notes))
                {
                    doc.Add(new Paragraph(" "));
                    doc.Add(new Paragraph("Notlar:", boldFont));
                    doc.Add(new Paragraph(offer.Notes, normalFont));
                }

                // Terms
                if (!string.IsNullOrEmpty(offer.Terms))
                {
                    doc.Add(new Paragraph(" "));
                    doc.Add(new Paragraph("Şartlar ve Koşullar:", boldFont));
                    doc.Add(new Paragraph(offer.Terms, normalFont));
                }

                // Footer
                doc.Add(new Paragraph(" "));
                doc.Add(new Chunk(separator));
                doc.Add(new Paragraph($"Hazırlayan: {offer.PreparedByUserName}  |  {companyName}", smallFont));

                doc.Close();
                return ms.ToArray();
            }
        }

        private void AddItemCell(PdfPTable table, string text, Font font, BaseColor bg, int align)
        {
            var cell = new PdfPCell(new Phrase(text, font))
            {
                BackgroundColor = bg,
                HorizontalAlignment = align,
                Padding = 5
            };
            table.AddCell(cell);
        }

        private void AddTotalRow(PdfPTable table, string label, string value, Font labelFont, Font valueFont)
        {
            table.AddCell(new PdfPCell(new Phrase(label, labelFont))
            { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 3 });
            table.AddCell(new PdfPCell(new Phrase(value, valueFont))
            { Border = 0, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 3 });
        }

        public void SendByEmail(int offerId, string toEmail)
        {
            var pdfBytes = GeneratePdf(offerId);
            var offer = _offerRepository.GetById(offerId);

            var smtpServer = _settingRepository.GetValue("SmtpServer");
            var smtpPort = int.Parse(_settingRepository.GetValue("SmtpPort", "587"));
            var smtpUser = _settingRepository.GetValue("SmtpUsername");
            var smtpPass = _settingRepository.GetValue("SmtpPassword");
            var companyName = _settingRepository.GetValue("CompanyName", "CRM PBX Suite");

            using (var client = new SmtpClient(smtpServer, smtpPort))
            {
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(smtpUser, smtpPass);

                var mail = new MailMessage
                {
                    From = new MailAddress(smtpUser, companyName),
                    Subject = $"Teklif: {offer.OfferNumber}",
                    Body = $"Sayın {offer.CustomerName},\n\nTeklifimiz ekte sunulmuştur.\n\nSaygılarımızla,\n{companyName}",
                    IsBodyHtml = false
                };
                mail.To.Add(toEmail);
                mail.Attachments.Add(new Attachment(new MemoryStream(pdfBytes), $"Teklif_{offer.OfferNumber}.pdf", "application/pdf"));
                client.Send(mail);
            }
        }

        public decimal GetTotalSalesAmount(DateTime? startDate = null, DateTime? endDate = null) =>
            _offerRepository.GetTotalSalesAmount(startDate, endDate);
    }
}
