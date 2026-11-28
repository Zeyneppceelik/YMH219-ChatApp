using System.Net;
using System.Net.Sockets;

namespace ChatServerGUI
{
    public partial class Form1 : Form
    {
        private readonly ChatServer _server = new ChatServer();

        public Form1()
        {
            InitializeComponent();

            btnStart.Click += btnStart_Click;
            btnStop.Click += btnStop_Click;
            FormClosing += (s, e) => _server.Stop();
            Load += (s, e) => lblIp.Text = "Bu bilgisayarın IP adresi: " + GetLocalIpAddresses();

            // Sunucu olayları arka plan görevlerinden gelir; arayüzü güncellemek için UI thread'ine geçilir
            _server.Log += message => RunOnUi(() => AddLog(message));
            _server.ClientsChanged += () => RunOnUi(RefreshClientList);
        }

        private void btnStart_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text, out int port) || port < 1024 || port > 65535)
            {
                MessageBox.Show("Lütfen 1024 ile 65535 arasında bir port numarası girin.", "Geçersiz Port",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _server.Start(port);
                UpdateStatus();
            }
            catch (SocketException ex)
            {
                MessageBox.Show($"Sunucu {port} portunda başlatılamadı:\n{ex.Message}\n\nPort başka bir program tarafından kullanılıyor olabilir.",
                    "Sunucu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStop_Click(object? sender, EventArgs e)
        {
            _server.Stop();
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            bool running = _server.IsRunning;
            btnStart.Enabled = !running;
            btnStop.Enabled = running;
            txtPort.Enabled = !running;
            lblStatus.Text = running ? $"Durum: Açık (port {_server.Port})" : "Durum: Kapalı";
            lblStatus.ForeColor = running ? Color.ForestGreen : Color.Firebrick;
        }

        private void RefreshClientList()
        {
            var clients = _server.GetClients();
            lstClients.Items.Clear();
            foreach (var client in clients)
                lstClients.Items.Add(client);
            lblClients.Text = $"Bağlı istemciler ({clients.Count}):";
        }

        private void AddLog(string message)
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }

        // Başka bir thread'den çağrılırsa işlemi arayüz thread'ine aktarır
        private void RunOnUi(Action action)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        // İstemcilerin bağlanabilmesi için bu bilgisayarın yerel ağ IPv4 adres(ler)i
        private static string GetLocalIpAddresses()
        {
            try
            {
                var addresses = Dns.GetHostAddresses(Dns.GetHostName())
                    .Where(a => a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a))
                    .Select(a => a.ToString())
                    .ToList();
                return addresses.Count > 0 ? string.Join(", ", addresses) + "  (aynı bilgisayar için 127.0.0.1)" : "127.0.0.1";
            }
            catch (SocketException)
            {
                return "127.0.0.1";
            }
        }
    }
}
