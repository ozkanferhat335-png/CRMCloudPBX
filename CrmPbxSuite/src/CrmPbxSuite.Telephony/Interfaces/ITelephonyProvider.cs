using System;

namespace CrmPbxSuite.Telephony.Interfaces
{
    /// <summary>
    /// Tüm telefon entegrasyon sağlayıcılarının uygulaması gereken arayüz.
    /// </summary>
    public interface ITelephonyProvider : IDisposable
    {
        string ProviderName { get; }
        bool IsConnected { get; }

        event EventHandler<CallEventArgs> IncomingCall;
        event EventHandler<CallEventArgs> CallAnswered;
        event EventHandler<CallEventArgs> CallEnded;
        event EventHandler<ConnectionEventArgs> ConnectionStatusChanged;

        void Connect();
        void Disconnect();
        void Dial(string number);
        void HangUp();
        void Answer();
    }

    public class CallEventArgs : EventArgs
    {
        public string CallerNumber { get; set; }
        public string CalledNumber { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string CallId { get; set; }
    }

    public class ConnectionEventArgs : EventArgs
    {
        public bool IsConnected { get; set; }
        public string Message { get; set; }
    }
}
