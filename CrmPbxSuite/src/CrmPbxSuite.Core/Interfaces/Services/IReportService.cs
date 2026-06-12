using System;
using System.Collections.Generic;

namespace CrmPbxSuite.Core.Interfaces.Services
{
    public interface IReportService
    {
        // Call Reports
        object GetDailyCallReport(DateTime date);
        object GetMonthlyCallReport(int year, int month);
        object GetOperatorCallReport(DateTime start, DateTime end);

        // Sales Reports
        object GetSalesConversionReport(DateTime start, DateTime end);
        object GetCustomerAcquisitionReport(DateTime start, DateTime end);
        object GetOpportunityPipelineReport();

        // Performance Reports
        object GetOperatorPerformanceReport(DateTime start, DateTime end);

        // Export
        byte[] ExportToPdf(string reportType, object reportData);
        byte[] ExportToExcel(string reportType, object reportData);
    }
}
