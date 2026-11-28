using System;
using System.Net.Sockets;
using System.Windows.Forms;

namespace ChatClientGUI
{
    public partial class Form1 : Form
    {
        // Sunucuyla iletişimi yöneten sınıf (TcpClient + StreamReader/StreamWriter)
        private readonly ChatConnection connection = new ChatConnection();

        // Form ilk oluşturulduğunda çalışan metot (Constructor)
        public Form1()
        {
            // Bu satır, form üzerine koyduğunuz butonları, textbox'ları vb. çizer.
            InitializeComponent();

            // Bağlantı olayları arka plandan gelir; AppendTextToChatBox ve RunOnUi arayüz thread'ine geçer
            connection.MessageReceived += message => AppendTextToChatBox(message);
            connection.Disconnected += reason => RunOnUi(() =>
            {
                AppendTextToChatBox(reason);
                SetConnectedState(false);
            });
        }

        // Form yüklendiğinde başlangıç ayarlarını yapan metot
        private void Form1_Load(object sender, EventArgs e)
        {
            SetConnectedState(false);
        }

        // "Bağlan" butonuna tıklandığında çalışacak kod
        private async void btnConnect_Click(object sender, EventArgs e)
        {
            // Kullanıcı adı boş mu diye kontrol et
            string username = txtUsername.Text.Trim();
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Lütfen bir kullanıcı adı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Lütfen geçerli bir port numarası girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnConnect.Enabled = false;
            lblStatus.Text = "Durum: Bağlanıyor...";
            try
            {
                // Sunucuya bağlanmayı dene (kullanıcı adı ilk satır olarak gönderilir)
                await connection.ConnectAsync(txtServerIp.Text.Trim(), port, username);

                AppendTextToChatBox($"Sunucuya bağlandı! ({txtServerIp.Text}:{port})");
                SetConnectedState(true);
                txtMessageBox.Focus(); // İmleci mesaj yazma kutusuna odakla
            }
            catch (Exception ex) when (ex is SocketException || ex is IOException || ex is ArgumentException)
            {
                // Uygulama kapanmaz, kullanıcıya hata gösterilir
                MessageBox.Show("Sunucuya bağlanılamadı: " + ex.Message +
                    "\n\nSunucunun açık olduğundan, IP adresi ve portun doğru olduğundan emin olun.",
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetConnectedState(false);
            }
        }

        // "Bağlantıyı Kes" butonuna tıklandığında çalışacak kod
        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            connection.Disconnect();
        }

        // "Gönder" butonuna tıklandığında çalışacak kod
        private async void btnSend_Click(object sender, EventArgs e)
        {
            string message = txtMessageBox.Text.Trim();
            if (!connection.IsConnected || string.IsNullOrWhiteSpace(message))
                return;

            try
            {
                await connection.SendAsync(message);

                // Kendi mesajımızı da "[Siz]:" olarak ekranda gösterelim
                // (özel mesajlarda sunucu zaten "[Özel -> ad]" şeklinde onay gönderiyor)
                if (!message.StartsWith("/w ", StringComparison.OrdinalIgnoreCase))
                    AppendTextToChatBox($"[Siz]: {message}");
                txtMessageBox.Clear(); // Mesaj kutusunu temizle
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is InvalidOperationException)
            {
                MessageBox.Show("Mesaj gönderilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bağlı / bağlı değil durumuna göre butonları ve durum yazısını ayarlar
        private void SetConnectedState(bool connected)
        {
            btnConnect.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            txtServerIp.ReadOnly = connected;
            txtPort.ReadOnly = connected;
            txtUsername.ReadOnly = connected;
            btnSend.Enabled = connected;
            txtMessageBox.Enabled = connected;

            lblStatus.Text = connected ? $"Durum: Bağlı ({connection.Username})" : "Durum: Bağlı değil";
            lblStatus.ForeColor = connected ? Color.ForestGreen : Color.Firebrick;
        }

        // ÖNEMLİ: Arayüz elemanlarını (TextBox gibi) başka bir thread'den güvenli bir şekilde güncellemek için bu metot şart!
        private void AppendTextToChatBox(string text)
        {
            // Eğer bu metot, arayüzün kendi thread'i dışında bir yerden çağrıldıysa...
            if (InvokeRequired)
            {
                //...bu metodu arayüz thread'i üzerinden tekrar çağır.
                this.Invoke(new Action<string>(AppendTextToChatBox), new object[] { text });
                return;
            }
            // Artık arayüz thread'indeyiz, textbox'ı güvenle güncelleyebiliriz.
            string saat = DateTime.Now.ToString("HH:mm:ss");
            txtChatBox.AppendText($"[{saat}] {text}" + Environment.NewLine);
        }

        // Verilen işlemi arayüz thread'inde çalıştırır
        private void RunOnUi(Action action)
        {
            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke(action);
            else action();
        }

        // Form üzerindeki 'X' butonuna basıldığında, uygulama kapanmadan önce çalışır
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Program kapanırken bağlantıyı da düzgünce kapat.
            connection.Disconnect();
        }

        // Mesaj yazma kutusundayken Enter'a basıldığında da mesajı göndermek için
        private void txtMessageBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Enter'a basınca "Gönder" butonuna tıklanmış gibi yap
                btnSend.PerformClick();
                // Enter tuşunun "bip" sesini engelle
                e.SuppressKeyPress = true;
            }
        }
    }
}
