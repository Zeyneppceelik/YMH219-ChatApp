using System.Net.Sockets;
using System.Text;

namespace ChatClientGUI
{
    /// <summary>
    /// İstemcinin sunucuyla bağlantısı. TcpClient üzerinden StreamReader/StreamWriter ile
    /// satır satır mesaj gönderir ve alır. Gelen mesajlar arka planda async olarak dinlenir.
    /// </summary>
    public class ChatConnection
    {
        private TcpClient? _client;
        private StreamReader? _reader;
        private StreamWriter? _writer;
        private CancellationTokenSource? _cts;

        public bool IsConnected { get; private set; }
        public string Username { get; private set; } = "";

        /// <summary>Sunucudan bir mesaj geldiğinde tetiklenir (arka plan thread'inden).</summary>
        public event Action<string>? MessageReceived;

        /// <summary>Bağlantı kapandığında tetiklenir; parametre kapanma sebebidir.</summary>
        public event Action<string>? Disconnected;

        /// <summary>
        /// Sunucuya bağlanır ve ilk satır olarak kullanıcı adını gönderir.
        /// Bağlanılamazsa SocketException fırlatır (5 saniye zaman aşımı).
        /// </summary>
        public async Task ConnectAsync(string host, int port, string username)
        {
            if (IsConnected)
                throw new InvalidOperationException("Zaten bağlısınız.");

            var client = new TcpClient();
            try
            {
                using (var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5)))
                {
                    await client.ConnectAsync(host, port, timeout.Token);
                }
            }
            catch (OperationCanceledException)
            {
                client.Dispose();
                throw new SocketException((int)SocketError.TimedOut);
            }
            catch
            {
                client.Dispose();
                throw;
            }

            _client = client;
            NetworkStream stream = client.GetStream();
            _reader = new StreamReader(stream, Encoding.UTF8);
            _writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

            Username = username;
            await _writer.WriteLineAsync(username);   // Protokol: ilk satır kullanıcı adı

            IsConnected = true;
            _cts = new CancellationTokenSource();
            _ = ReceiveLoopAsync(_cts.Token);
        }

        /// <summary>Sunucuya bir mesaj gönderir.</summary>
        public async Task SendAsync(string message)
        {
            if (!IsConnected || _writer == null)
                throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");

            // Protokol satır tabanlı olduğu için mesaj içindeki satır sonları boşluğa çevrilir
            message = message.Replace("\r", " ").Replace("\n", " ");
            await _writer.WriteLineAsync(message);
        }

        /// <summary>Bağlantıyı kullanıcı isteğiyle kapatır.</summary>
        public void Disconnect()
        {
            if (!IsConnected) return;
            _cts?.Cancel();
            _client?.Close();   // ReadLineAsync sonlanır, ReceiveLoopAsync Disconnected olayını tetikler
        }

        // Sunucudan gelen satırları sürekli okuyan döngü
        private async Task ReceiveLoopAsync(CancellationToken token)
        {
            string reason = "Sunucu bağlantıyı kapattı.";
            try
            {
                while (!token.IsCancellationRequested)
                {
                    string? line = await _reader!.ReadLineAsync(token);
                    if (line == null) break;   // Sunucu bağlantıyı kapattı
                    MessageReceived?.Invoke(line);
                }
            }
            catch (OperationCanceledException) { reason = "Bağlantı kesildi."; }
            catch (ObjectDisposedException) { reason = "Bağlantı kesildi."; }
            catch (IOException) { reason = token.IsCancellationRequested ? "Bağlantı kesildi." : "Sunucuyla bağlantı koptu."; }
            finally
            {
                IsConnected = false;
                _client?.Close();
                _client = null;
                Disconnected?.Invoke(reason);
            }
        }
    }
}
