using System;
using System.IO.Ports;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using CrmPbxSuite.Telephony.Interfaces;

namespace CrmPbxSuite.Telephony.CallerID
{
    /// <summary>
    /// Seri port üzerinden Caller ID cihazı ile entegrasyon.
    /// Modem tabanlı ve analog hat adaptörleri için de kullanılabilir.
    /// </summary>
    public class CallerIdProvider : ITelephonyProvider
    {
        private SerialPort _serialPort;
        private Thread _readThread;
        private bool _isRunning;
        private readonly string _portName;
        private readonly int _baudRate;
        private readonly StringBuilder _buffer = new StringBuilder();

        public string ProviderName => "Caller ID / Modem";
        public bool IsConnected => _serialPort?.IsOpen ?? false;

        public event EventHandler<CallEventArgs> IncomingCall;
        public event EventHandler<CallEventArgs> CallAnswered;
        public event EventHandler<CallEventArgs> CallEnded;
        public event EventHandler<ConnectionEventArgs> ConnectionStatusChanged;

        public CallerIdProvider(string portName, int baudRate = 9600)
        {
            _portName = portName;
            _baudRate = baudRate;
        }

        public void Connect()
        {
            try
            {
                _serialPort = new SerialPort(_portName, _baudRate, Parity.None, 8, StopBits.One)
                {
                    ReadTimeout = 500,
                    WriteTimeout = 500,
                    DtrEnable = true,
                    RtsEnable = true
                };

                _serialPort.Open();

                // Initialize modem for Caller ID
                _serialPort.WriteLine("ATZ");
                Thread.Sleep(500);
                _serialPort.WriteLine("AT+VCID=1"); // Enable Caller ID
                Thread.Sleep(200);
                _serialPort.DiscardInBuffer();

                _isRunning = true;
                _readThread = new Thread(ReadLoop) { IsBackground = true, Name = "CallerID-Reader" };
                _readThread.Start();

                ConnectionStatusChanged?.Invoke(this, new ConnectionEventArgs
                { IsConnected = true, Message = $"{_portName} bağlantısı kuruldu." });
            }
            catch (Exception ex)
            {
                ConnectionStatusChanged?.Invoke(this, new ConnectionEventArgs
                { IsConnected = false, Message = $"Bağlantı hatası: {ex.Message}" });
                throw;
            }
        }

        public void Disconnect()
        {
            _isRunning = false;
            _readThread?.Join(2000);
            _serialPort?.Close();
            _serialPort?.Dispose();
            ConnectionStatusChanged?.Invoke(this, new ConnectionEventArgs
            { IsConnected = false, Message = "Bağlantı kesildi." });
        }

        private void ReadLoop()
        {
            while (_isRunning)
            {
                try
                {
                    if (_serialPort.BytesToRead > 0)
                    {
                        var data = _serialPort.ReadExisting();
                        _buffer.Append(data);
                        ProcessBuffer();
                    }
                    Thread.Sleep(50);
                }
                catch (TimeoutException) { }
                catch (Exception ex)
                {
                    if (_isRunning)
                    {
                        ConnectionStatusChanged?.Invoke(this, new ConnectionEventArgs
                        { IsConnected = false, Message = $"Okuma hatası: {ex.Message}" });
                    }
                }
            }
        }

        private void ProcessBuffer()
        {
            var content = _buffer.ToString();

            // RING detection
            if (content.Contains("RING"))
            {
                // Try to extract caller ID from buffer
                var callerNumber = ExtractCallerNumber(content);
                if (!string.IsNullOrEmpty(callerNumber))
                {
                    IncomingCall?.Invoke(this, new CallEventArgs
                    {
                        CallerNumber = callerNumber,
                        Timestamp = DateTime.Now,
                        CallId = Guid.NewGuid().ToString()
                    });
                    _buffer.Clear();
                }
            }

            // Prevent buffer overflow
            if (_buffer.Length > 2048)
                _buffer.Clear();
        }

        private string ExtractCallerNumber(string data)
        {
            // Standard Caller ID format: NMBR = 05XXXXXXXXX
            var nmbr = Regex.Match(data, @"NMBR\s*=\s*(\d+)");
            if (nmbr.Success) return nmbr.Groups[1].Value;

            // Alternative format
            var alt = Regex.Match(data, @"NUMBER\s*:\s*(\d+)");
            if (alt.Success) return alt.Groups[1].Value;

            // Raw number after RING
            var raw = Regex.Match(data, @"RING\r?\n(\d{10,11})");
            if (raw.Success) return raw.Groups[1].Value;

            return null;
        }

        public void Dial(string number)
        {
            if (!IsConnected) throw new InvalidOperationException("Bağlantı yok.");
            _serialPort.WriteLine($"ATDT{number}");
        }

        public void HangUp()
        {
            if (!IsConnected) return;
            _serialPort.WriteLine("ATH");
        }

        public void Answer()
        {
            if (!IsConnected) return;
            _serialPort.WriteLine("ATA");
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
