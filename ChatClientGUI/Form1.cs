using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

// Projenizin isminin "ChatClientGUI" olduğundan emin olun.
// Farklıysa, buradaki "ChatClientGUI" yazısını kendi proje adınızla değiştirin.
namespace ChatClientGUI
{
    public partial class Form1 : Form
    {
        private TcpClient client;
        private NetworkStream stream;
        private Thread receiveThread;

        // Form ilk oluşturulduğunda çalışan metot (Constructor)
        public Form1()
        {
            // Bu satır, form üzerine koyduğunuz butonları, textbox'ları vb. çizer.
            // Asla silinmemelidir. Bir önceki hatanızın sebebi bu satırın olmamasıydı.
            InitializeComponent();
        }

        // Form yüklendiğinde başlangıç ayarlarını yapan metot
        private void Form1_Load(object sender, EventArgs e)
        {
            // Program ilk açıldığında "Gönder" butonu ve mesaj kutusu pasif olsun.
            btnSend.Enabled = false;
            txtMessageBox.Enabled = false;
        }

        // "Bağlan" butonuna tıklandığında çalışacak kod
        private void btnConnect_Click(object sender, EventArgs e)
        {
            // Kullanıcı adı boş mu diye kontrol et
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Lütfen bir kullanıcı adı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Metodun devamını çalıştırma
            }

            try
            {
                // Sunucuya bağlanmayı dene
                client = new TcpClient("127.0.0.1", 7890);
                stream = client.GetStream();

                // 1. Adım: Kullanıcı adını sunucuya gönder
                string username = txtUsername.Text;
                byte[] usernameBytes = Encoding.UTF8.GetBytes(username);
                stream.Write(usernameBytes, 0, usernameBytes.Length);

                // 2. Adım: Sunucudan gelen mesajları dinlemek için arkaplanda bir thread başlat
                receiveThread = new Thread(ReceiveMessages);
                receiveThread.IsBackground = true; // Ana form kapanınca bu thread de otomatik kapansın
                receiveThread.Start();

                AppendTextToChatBox("Sunucuya bağlandı!");

                // Bağlantı başarılı olduğunda arayüzü güncelle
                btnConnect.Enabled = false;
                txtUsername.ReadOnly = true;
                btnSend.Enabled = true;
                txtMessageBox.Enabled = true;
                txtMessageBox.Focus(); // İmleci mesaj yazma kutusuna odakla
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sunucuya bağlanılamadı: " + ex.Message, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // "Gönder" butonuna tıklandığında çalışacak kod
        private void btnSend_Click(object sender, EventArgs e)
        {
            // Bağlantı var mı ve mesaj kutusu boş değil mi diye kontrol et
            if (client != null && client.Connected && !string.IsNullOrWhiteSpace(txtMessageBox.Text))
            {
                string message = txtMessageBox.Text;
                byte[] buffer = Encoding.UTF8.GetBytes(message);
                stream.Write(buffer, 0, buffer.Length);

                // Kendi mesajımızı da "[Siz]:" olarak ekranda gösterelim
                AppendTextToChatBox($"[Siz]: {message}");
                txtMessageBox.Clear(); // Mesaj kutusunu temizle
            }
        }

        // Arkaplanda sürekli çalışarak sunucudan gelen mesajları dinleyen metot
        private void ReceiveMessages()
        {
            byte[] buffer = new byte[4096]; // Gelen veriler için 4KB'lık bir alan
            try
            {
                while (true)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    // Eğer 0 byte okunursa, sunucu bağlantıyı kapatmış demektir
                    if (bytesRead == 0) break;

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    AppendTextToChatBox(message); // Gelen mesajı ekrana yazdır
                }
            }
            catch
            {
                // Hata oluşursa veya bağlantı aniden koparsa
            }
            finally
            {
                // Döngü bittiğinde veya hata olduğunda bağlantının koptuğunu belirt
                AppendTextToChatBox("Sunucuyla bağlantı koptu.");
            }
        }

        // ÖNEMLİ: Arayüz elemanlarını (TextBox gibi) başka bir thread'den güvenli bir şekilde güncellemek için bu metot şart!
        private void AppendTextToChatBox(string text)
        {
            // Eğer bu metot, arayüzün kendi thread'i dışında bir yerden (örneğin ReceiveMessages'dan) çağrıldıysa...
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

        // Form üzerindeki 'X' butonuna basıldığında, uygulama kapanmadan önce çalışır
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Program kapanırken bağlantıyı da düzgünce kapat.
            client?.Close();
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

