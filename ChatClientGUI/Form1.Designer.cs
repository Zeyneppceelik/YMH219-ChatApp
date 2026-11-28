namespace ChatClientGUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblServerIp = new Label();
            txtServerIp = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            label1 = new Label();
            txtUsername = new TextBox();
            btnConnect = new Button();
            btnDisconnect = new Button();
            lblStatus = new Label();
            txtChatBox = new TextBox();
            txtMessageBox = new TextBox();
            btnSend = new Button();
            SuspendLayout();
            //
            // lblServerIp
            //
            lblServerIp.AutoSize = true;
            lblServerIp.Location = new Point(17, 21);
            lblServerIp.Name = "lblServerIp";
            lblServerIp.Text = "Sunucu IP:";
            //
            // txtServerIp
            //
            txtServerIp.Location = new Point(140, 18);
            txtServerIp.Name = "txtServerIp";
            txtServerIp.Size = new Size(200, 31);
            txtServerIp.TabIndex = 0;
            txtServerIp.Text = "127.0.0.1";
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Location = new Point(360, 21);
            lblPort.Name = "lblPort";
            lblPort.Text = "Port:";
            //
            // txtPort
            //
            txtPort.Location = new Point(410, 18);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(80, 31);
            txtPort.TabIndex = 1;
            txtPort.Text = "7890";
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Location = new Point(17, 66);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Text = "Kullanıcı Adı:";
            //
            // txtUsername
            //
            txtUsername.Location = new Point(140, 63);
            txtUsername.Margin = new Padding(4, 5, 4, 5);
            txtUsername.MaxLength = 20;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(200, 31);
            txtUsername.TabIndex = 2;
            //
            // btnConnect
            //
            btnConnect.Location = new Point(360, 59);
            btnConnect.Margin = new Padding(4, 5, 4, 5);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(120, 38);
            btnConnect.TabIndex = 3;
            btnConnect.Text = "Bağlan";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            //
            // btnDisconnect
            //
            btnDisconnect.Enabled = false;
            btnDisconnect.Location = new Point(488, 59);
            btnDisconnect.Margin = new Padding(4, 5, 4, 5);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(156, 38);
            btnDisconnect.TabIndex = 4;
            btnDisconnect.Text = "Bağlantıyı Kes";
            btnDisconnect.UseVisualStyleBackColor = true;
            btnDisconnect.Click += btnDisconnect_Click;
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.Location = new Point(17, 108);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Durum: Bağlı değil";
            //
            // txtChatBox
            //
            txtChatBox.BackColor = Color.White;
            txtChatBox.Location = new Point(17, 140);
            txtChatBox.Margin = new Padding(4, 5, 4, 5);
            txtChatBox.Multiline = true;
            txtChatBox.Name = "txtChatBox";
            txtChatBox.ReadOnly = true;
            txtChatBox.ScrollBars = ScrollBars.Vertical;
            txtChatBox.Size = new Size(627, 370);
            txtChatBox.TabIndex = 7;
            txtChatBox.TabStop = false;
            //
            // txtMessageBox
            //
            txtMessageBox.Location = new Point(17, 528);
            txtMessageBox.Margin = new Padding(4, 5, 4, 5);
            txtMessageBox.Name = "txtMessageBox";
            txtMessageBox.PlaceholderText = "Mesaj yazın... (özel mesaj: /w kullanıcıadı mesaj)";
            txtMessageBox.Size = new Size(505, 31);
            txtMessageBox.TabIndex = 5;
            txtMessageBox.KeyDown += txtMessageBox_KeyDown;
            //
            // btnSend
            //
            btnSend.Location = new Point(537, 524);
            btnSend.Margin = new Padding(4, 5, 4, 5);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(107, 38);
            btnSend.TabIndex = 6;
            btnSend.Text = "Gönder";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(663, 580);
            Controls.Add(btnSend);
            Controls.Add(txtMessageBox);
            Controls.Add(txtChatBox);
            Controls.Add(lblStatus);
            Controls.Add(btnDisconnect);
            Controls.Add(btnConnect);
            Controls.Add(txtUsername);
            Controls.Add(label1);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            Controls.Add(txtServerIp);
            Controls.Add(lblServerIp);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chat Uygulaması";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblServerIp;
        private System.Windows.Forms.TextBox txtServerIp;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtChatBox;
        private System.Windows.Forms.TextBox txtMessageBox;
        private System.Windows.Forms.Button btnSend;
    }
}
