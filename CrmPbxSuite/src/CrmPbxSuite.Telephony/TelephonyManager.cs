using System;
using CrmPbxSuite.Core.Enums;
using CrmPbxSuite.Core.Interfaces.Services;
using CrmPbxSuite.Telephony.CallerID;
using CrmPbxSuite.Telephony.Interfaces;
using CrmPbxSuite.Telephony.SIP;

namespace CrmPbxSuite.Telephony
{
    /// <summary>
    /// Telefon entegrasyon yöneticisi. Seçilen sağlayıcıyı başlatır ve olayları yönetir.
    /// </summary>
    public class TelephonyManager : IDisposable
    {
        private ITelephonyProvider _provider;
        private readonly ICallService _callService;

        public event EventHandler<Interfaces.CallEventArgs> IncomingCall;
        public event EventHandler<Interfaces.ConnectionEventArgs> ConnectionStatusChanged;

        public bool IsConnected => _provider?.IsConnected ?? false;
        public string ProviderName => _provider?.ProviderName ?? "Bağlı Değil";

        public TelephonyManager(ICallService callService)
        {
            _callService = callService;
        }

        public void Initialize(TelephonyType type, string server = null, int port = 5060,
            string username = null, string password = null,
            string comPort = "COM1", int baudRate = 9600)
        {
            _provider?.Dispose();

            switch (type)
            {
                case TelephonyType.SIP:
                case TelephonyType.CloudPBX:
                case TelephonyType.IPPBX:
                    _provider = new SipProvider(server, port, username, password);
                    break;

                case TelephonyType.CallerID:
                case TelephonyType.AnalogAdapter:
                case TelephonyType.Modem:
                    _provider = new CallerIdProvider(comPort, baudRate);
                    break;

                default:
                    throw new NotSupportedException($"Desteklenmeyen telefon tipi: {type}");
            }

            _provider.IncomingCall += OnIncomingCall;
            _provider.ConnectionStatusChanged += OnConnectionStatusChanged;
        }

        public void Connect()
        {
            if (_provider == null)
                throw new InvalidOperationException("Telefon sağlayıcısı başlatılmadı.");
            _provider.Connect();
        }

        public void Disconnect()
        {
            _provider?.Disconnect();
        }

        public void Dial(string number)
        {
            _provider?.Dial(number);
        }

        private void OnIncomingCall(object sender, Interfaces.CallEventArgs e)
        {
            // Notify call service (which will look up customer and fire its own event)
            _callService.HandleIncomingCall(e.CallerNumber);

            // Also fire our own event for UI
            IncomingCall?.Invoke(this, e);
        }

        private void OnConnectionStatusChanged(object sender, Interfaces.ConnectionEventArgs e)
        {
            ConnectionStatusChanged?.Invoke(this, e);
        }

        public void Dispose()
        {
            _provider?.Dispose();
        }
    }
}
