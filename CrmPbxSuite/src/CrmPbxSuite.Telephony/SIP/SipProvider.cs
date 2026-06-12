using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using CrmPbxSuite.Telephony.Interfaces;

namespace CrmPbxSuite.Telephony.SIP
{
    /// <summary>
    /// SIP protokolü üzerinden PBX entegrasyonu.
    /// SIP INVITE mesajlarını dinleyerek gelen aramaları algılar.
    /// </summary>
    public class SipProvider : ITelephonyProvider
    {
        private readonly string _sipServer;
        private readonly int _sipPort;
        private readonly string _username;
        private readonly string _password;
        private UdpClient _udpClient;
        private Thread _listenThread;
        private bool _isRunning;
        private bool _isConnected;

        public string ProviderName => "SIP / IP PBX";
        public bool IsConnected => _isConnected;

        public event EventHandler<CallEventArgs> IncomingCall;
        public event EventHandler<CallEventArgs> CallAnswered;
        public event EventHandler<CallEventArgs> CallEnded;
        public event EventHandler<ConnectionEventArgs> ConnectionStatusChanged;

        public SipProvider(string sipServer, int sipPort, string username, string password)
        {
            _sipServer = sipServer;
            _sipPort = sipPort;
            _username = username;
            _password = password;
        }

        public void Connect()
        {
            try
            {
                _udpClient = new UdpClient(_sipPort);
                _isRunning = true;
                _isConnected = true;

                _listenThread = new Thread(ListenLoop) { IsBackground = true, Name = "SIP-Listener" };
                _listenThread.Start();

                // Send REGISTER
                SendRegister();

                ConnectionStatusChanged?.Invoke(this, new ConnectionEventArgs
                { IsConnected = true, Message = $"SIP sunucusuna bağlandı: {_sipServer}:{_sipPort}" });
            }
            catch (Exception ex)
            {
                _isConnected = false;
                ConnectionStatusChanged?.Invoke(this, new ConnectionEventArgs
                { IsConnected = false, Message = $"SIP bağlantı hatası: {ex.Message}" });
                throw;
            }
        }

        public void Disconnect()
        {
            _isRunning = false;
            _isConnected = false;
            _listenThread?.Join(2000);
            _udpClient?.Close();
            ConnectionStatusChanged?.Invoke(this, new ConnectionEventArgs
            { IsConnected = false, Message = "SIP bağlantısı kesildi." });
        }

        private void ListenLoop()
        {
            var remoteEp = new IPEndPoint(IPAddress.Any, 0);
            while (_isRunning)
            {
                try
                {
                    var data = _udpClient.Receive(ref remoteEp);
                    var message = Encoding.UTF8.GetString(data);
                    ProcessSipMessage(message);
                }
                catch (SocketException) { if (!_isRunning) break; }
                catch (Exception ex)
                {
                    if (_isRunning)
                        ConnectionStatusChanged?.Invoke(this, new ConnectionEventArgs
                        { IsConnected = false, Message = $"SIP dinleme hatası: {ex.Message}" });
                }
            }
        }

        private void ProcessSipMessage(string message)
        {
            // Detect INVITE (incoming call)
            if (message.StartsWith("INVITE"))
            {
                var callerNumber = ExtractCallerFromInvite(message);
                var callId = ExtractHeader(message, "Call-ID");

                IncomingCall?.Invoke(this, new CallEventArgs
                {
                    CallerNumber = callerNumber,
                    CallId = callId,
                    Timestamp = DateTime.Now
                });

                // Send 100 Trying
                SendTrying(message);
            }
            else if (message.StartsWith("BYE"))
            {
                var callId = ExtractHeader(message, "Call-ID");
                CallEnded?.Invoke(this, new CallEventArgs
                { CallId = callId, Timestamp = DateTime.Now });
            }
        }

        private string ExtractCallerFromInvite(string message)
        {
            // From: "Name" <sip:number@server>
            var fromMatch = Regex.Match(message, @"From:.*?sip:(\+?[\d]+)@");
            if (fromMatch.Success) return fromMatch.Groups[1].Value;

            // P-Asserted-Identity
            var paiMatch = Regex.Match(message, @"P-Asserted-Identity:.*?sip:(\+?[\d]+)@");
            if (paiMatch.Success) return paiMatch.Groups[1].Value;

            return "Bilinmiyor";
        }

        private string ExtractHeader(string message, string headerName)
        {
            var match = Regex.Match(message, $@"{headerName}:\s*(.+)\r?\n");
            return match.Success ? match.Groups[1].Value.Trim() : "";
        }

        private void SendRegister()
        {
            var register = $"REGISTER sip:{_sipServer} SIP/2.0\r\n" +
                           $"Via: SIP/2.0/UDP {GetLocalIp()}:{_sipPort};branch=z9hG4bK{Guid.NewGuid():N}\r\n" +
                           $"From: <sip:{_username}@{_sipServer}>;tag={Guid.NewGuid():N}\r\n" +
                           $"To: <sip:{_username}@{_sipServer}>\r\n" +
                           $"Call-ID: {Guid.NewGuid():N}@{GetLocalIp()}\r\n" +
                           $"CSeq: 1 REGISTER\r\n" +
                           $"Contact: <sip:{_username}@{GetLocalIp()}:{_sipPort}>\r\n" +
                           $"Expires: 3600\r\n" +
                           $"Content-Length: 0\r\n\r\n";

            var bytes = Encoding.UTF8.GetBytes(register);
            _udpClient.Send(bytes, bytes.Length, _sipServer, _sipPort);
        }

        private void SendTrying(string inviteMessage)
        {
            var trying = "SIP/2.0 100 Trying\r\nContent-Length: 0\r\n\r\n";
            var bytes = Encoding.UTF8.GetBytes(trying);
            _udpClient.Send(bytes, bytes.Length, _sipServer, _sipPort);
        }

        private string GetLocalIp()
        {
            try
            {
                using (var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0))
                {
                    socket.Connect("8.8.8.8", 65530);
                    return ((IPEndPoint)socket.LocalEndPoint).Address.ToString();
                }
            }
            catch { return "127.0.0.1"; }
        }

        public void Dial(string number)
        {
            // Send SIP INVITE
            var invite = $"INVITE sip:{number}@{_sipServer} SIP/2.0\r\n" +
                         $"Via: SIP/2.0/UDP {GetLocalIp()}:{_sipPort};branch=z9hG4bK{Guid.NewGuid():N}\r\n" +
                         $"From: <sip:{_username}@{_sipServer}>;tag={Guid.NewGuid():N}\r\n" +
                         $"To: <sip:{number}@{_sipServer}>\r\n" +
                         $"Call-ID: {Guid.NewGuid():N}@{GetLocalIp()}\r\n" +
                         $"CSeq: 1 INVITE\r\n" +
                         $"Content-Length: 0\r\n\r\n";
            var bytes = Encoding.UTF8.GetBytes(invite);
            _udpClient.Send(bytes, bytes.Length, _sipServer, _sipPort);
        }

        public void HangUp() { /* Send BYE */ }
        public void Answer() { /* Send 200 OK */ }

        public void Dispose() => Disconnect();
    }
}
