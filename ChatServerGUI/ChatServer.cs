using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ChatServerGUI
{
    /// <summary>
    /// TCP sohbet sunucusu. TcpListener ile istemcileri kabul eder, her istemciyi ayrı bir
    /// async görevde dinler ve gelen mesajları diğer istemcilere iletir (broadcast).
    ///
    /// Basit metin protokolü (her mesaj bir satır):
    ///   - İstemcinin gönderdiği İLK satır kullanıcı adıdır.
    ///   - Sonraki her satır bir sohbet mesajıdır.
    /// </summary>
    public class ChatServer
    {
        private readonly List<ClientInfo> _clients = new List<ClientInfo>();
        private readonly object _lock = new object();   // _clients listesine aynı anda tek görev erişsin

        private TcpListener? _listener;
        private CancellationTokenSource? _cts;

        public bool IsRunning { get; private set; }
        public int Port { get; private set; }

        /// <summary>Sunucu kaydı (bağlanma, mesaj, hata vb.) oluştuğunda tetiklenir.</summary>
        public event Action<string>? Log;

        /// <summary>Bağlı istemci listesi değiştiğinde tetiklenir.</summary>
        public event Action? ClientsChanged;

        /// <summary>Şu an bağlı istemcilerin bir kopyası.</summary>
        public List<ClientInfo> GetClients()
        {
            lock (_lock)
            {
                return new List<ClientInfo>(_clients);
            }
        }

        /// <summary>Sunucuyu verilen portta başlatır. Tüm ağ arayüzlerini dinler (aynı yerel ağdan bağlanılabilir).</summary>
        public void Start(int port)
        {
            if (IsRunning) return;

            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();   // Port kullanılıyorsa SocketException fırlatır; form yakalar

            _cts = new CancellationTokenSource();
            Port = port;
            IsRunning = true;
            Log?.Invoke($"Sunucu {port} portunda başlatıldı. İstemciler bekleniyor...");

            _ = AcceptClientsAsync(_cts.Token);
        }

        /// <summary>Sunucuyu durdurur ve tüm istemcilerin bağlantısını kapatır.</summary>
        public void Stop()
        {
            if (!IsRunning) return;

            IsRunning = false;
            _cts?.Cancel();
            _listener?.Stop();

            List<ClientInfo> clients;
            lock (_lock)
            {
                clients = new List<ClientInfo>(_clients);
                _clients.Clear();
            }
            foreach (var client in clients)
                client.Tcp.Close();

            ClientsChanged?.Invoke();
            Log?.Invoke("Sunucu durduruldu.");
        }

        // Yeni bağlanan istemcileri sürekli kabul eden döngü
        private async Task AcceptClientsAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                TcpClient tcp;
                try
                {
                    tcp = await _listener!.AcceptTcpClientAsync(token);
                }
                catch (OperationCanceledException) { break; }   // Stop() çağrıldı
                catch (ObjectDisposedException) { break; }
                catch (SocketException ex)
                {
                    Log?.Invoke("Bağlantı kabul edilemedi: " + ex.Message);
                    continue;
                }

                // Her istemci kendi görevinde dinlenir, böylece döngü yeni istemcileri beklemeye devam eder
                _ = HandleClientAsync(tcp, token);
            }
        }

        // Tek bir istemciyle konuşan görev
        private async Task HandleClientAsync(TcpClient tcp, CancellationToken token)
        {
            ClientInfo? client = null;
            try
            {
                var reader = new StreamReader(tcp.GetStream(), Encoding.UTF8);

                // 1) İlk satır kullanıcı adı
                string? username = (await reader.ReadLineAsync(token))?.Trim();
                if (string.IsNullOrEmpty(username))
                    return;

                client = new ClientInfo(username, tcp);

                bool nameTaken;
                lock (_lock)
                {
                    nameTaken = _clients.Any(c => c.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
                    if (!nameTaken) _clients.Add(client);
                }

                if (nameTaken)
                {
                    await client.SendAsync($"--- \"{username}\" kullanıcı adı kullanılıyor. Lütfen başka bir ad seçin. ---");
                    Log?.Invoke($"{client.RemoteEndPoint} reddedildi: \"{username}\" adı kullanılıyor.");
                    client = null;   // listeye eklenmedi, finally'de çıkarılmasın
                    return;
                }

                ClientsChanged?.Invoke();
                Log?.Invoke($"{username} bağlandı ({client.RemoteEndPoint}).");
                await BroadcastAsync($"--- {username} sohbete katıldı. ---", null);

                // 2) Sonraki her satır bir sohbet mesajı
                while (!token.IsCancellationRequested)
                {
                    string? message = await reader.ReadLineAsync(token);
                    if (message == null) break;            // İstemci bağlantıyı kapattı
                    if (string.IsNullOrWhiteSpace(message)) continue;

                    // Özel mesaj: "/w kullanıcıadı mesaj"
                    if (message.StartsWith("/w ", StringComparison.OrdinalIgnoreCase))
                    {
                        await SendPrivateMessageAsync(client, message.Substring(3));
                        continue;
                    }

                    Log?.Invoke($"[{username}]: {message}");
                    await BroadcastAsync($"[{username}]: {message}", client);
                }
            }
            catch (OperationCanceledException) { }
            catch (IOException) { }                 // Bağlantı aniden koptu
            catch (ObjectDisposedException) { }
            finally
            {
                tcp.Close();

                if (client != null)
                {
                    bool removed;
                    lock (_lock) { removed = _clients.Remove(client); }

                    if (removed)
                    {
                        ClientsChanged?.Invoke();
                        Log?.Invoke($"{client.Username} ayrıldı.");
                        await BroadcastAsync($"--- {client.Username} sohbetten ayrıldı. ---", null);
                    }
                }
            }
        }

        /// <summary>"kullanıcıadı mesaj" biçimindeki metni yalnızca hedef kullanıcıya iletir.</summary>
        private async Task SendPrivateMessageAsync(ClientInfo sender, string text)
        {
            string[] parts = text.Trim().Split(' ', 2);
            if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[1]))
            {
                await sender.SendAsync("--- Özel mesaj biçimi: /w kullanıcıadı mesaj ---");
                return;
            }

            string targetName = parts[0];
            string privateText = parts[1].Trim();

            ClientInfo? target = GetClients()
                .FirstOrDefault(c => c.Username.Equals(targetName, StringComparison.OrdinalIgnoreCase));

            if (target == null)
            {
                await sender.SendAsync($"--- \"{targetName}\" adında bağlı bir kullanıcı yok. ---");
                return;
            }

            Log?.Invoke($"[Özel] {sender.Username} -> {target.Username}: {privateText}");
            try
            {
                await target.SendAsync($"[Özel] {sender.Username}: {privateText}");
                await sender.SendAsync($"[Özel -> {target.Username}]: {privateText}");
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException)
            {
                await sender.SendAsync($"--- Mesaj {target.Username} kullanıcısına iletilemedi. ---");
            }
        }

        /// <summary>Mesajı (gönderen hariç) tüm bağlı istemcilere iletir.</summary>
        private async Task BroadcastAsync(string message, ClientInfo? sender)
        {
            foreach (var client in GetClients())
            {
                if (client == sender) continue;

                try
                {
                    await client.SendAsync(message);
                }
                catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is InvalidOperationException)
                {
                    // Bu istemcinin bağlantısı kopmuş; kendi görevi kapanırken listeden çıkarılacak
                }
            }
        }
    }
}
