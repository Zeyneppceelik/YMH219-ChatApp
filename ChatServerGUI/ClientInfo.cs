using System.Net.Sockets;
using System.Text;

namespace ChatServerGUI
{
    /// <summary>
    /// Sunucuya bağlı bir istemcinin bilgileri: kullanıcı adı, IP adresi/portu ve bağlanma zamanı.
    /// Mesaj göndermek için kullanılan StreamWriter da burada tutulur.
    /// </summary>
    public class ClientInfo
    {
        // Aynı istemciye aynı anda iki görev yazmaya çalışırsa mesajlar karışmasın diye kilit
        private readonly SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);

        public string Username { get; }
        public string RemoteEndPoint { get; }
        public DateTime ConnectedAt { get; }

        internal TcpClient Tcp { get; }
        internal StreamWriter Writer { get; }

        public ClientInfo(string username, TcpClient tcp)
        {
            Username = username;
            Tcp = tcp;
            RemoteEndPoint = tcp.Client.RemoteEndPoint?.ToString() ?? "?";
            ConnectedAt = DateTime.Now;
            Writer = new StreamWriter(tcp.GetStream(), new UTF8Encoding(false)) { AutoFlush = true };
        }

        /// <summary>İstemciye tek satırlık bir mesaj gönderir.</summary>
        public async Task SendAsync(string message)
        {
            await _sendLock.WaitAsync();
            try
            {
                await Writer.WriteLineAsync(message);
            }
            finally
            {
                _sendLock.Release();
            }
        }

        /// <summary>Sunucu ekranındaki listede görünecek metin.</summary>
        public override string ToString()
        {
            return $"{Username}  -  {RemoteEndPoint}  -  {ConnectedAt:HH:mm:ss}";
        }
    }
}
