namespace ChatServerGUI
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

        private void InitializeComponent()
        {
            lblPort = new Label();
            txtPort = new TextBox();
            btnStart = new Button();
            btnStop = new Button();
            lblStatus = new Label();
            lblIp = new Label();
            lblClients = new Label();
            lstClients = new ListBox();
            lblLog = new Label();
            txtLog = new TextBox();
            btnSaveHistory = new Button();
            SuspendLayout();
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Location = new Point(12, 19);
            lblPort.Name = "lblPort";
            lblPort.Text = "Port:";
            //
            // txtPort
            //
            txtPort.Location = new Point(52, 15);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(70, 23);
            txtPort.TabIndex = 0;
            txtPort.Text = "7890";
            //
            // btnStart
            //
            btnStart.Location = new Point(134, 12);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(130, 30);
            btnStart.TabIndex = 1;
            btnStart.Text = "Sunucuyu Başlat";
            btnStart.UseVisualStyleBackColor = true;
            //
            // btnStop
            //
            btnStop.Enabled = false;
            btnStop.Location = new Point(270, 12);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(90, 30);
            btnStop.TabIndex = 2;
            btnStop.Text = "Durdur";
            btnStop.UseVisualStyleBackColor = true;
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.Location = new Point(376, 17);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Durum: Kapalı";
            //
            // lblIp
            //
            lblIp.AutoSize = true;
            lblIp.ForeColor = Color.DimGray;
            lblIp.Location = new Point(12, 50);
            lblIp.Name = "lblIp";
            lblIp.Text = "Bu bilgisayarın IP adresi: -";
            //
            // lblClients
            //
            lblClients.AutoSize = true;
            lblClients.Location = new Point(12, 80);
            lblClients.Name = "lblClients";
            lblClients.Text = "Bağlı istemciler (0):";
            //
            // lstClients
            //
            lstClients.FormattingEnabled = true;
            lstClients.IntegralHeight = false;
            lstClients.Location = new Point(12, 100);
            lstClients.Name = "lstClients";
            lstClients.Size = new Size(290, 360);
            lstClients.TabIndex = 3;
            //
            // lblLog
            //
            lblLog.AutoSize = true;
            lblLog.Location = new Point(316, 80);
            lblLog.Name = "lblLog";
            lblLog.Text = "Sunucu kayıtları:";
            //
            // txtLog
            //
            txtLog.BackColor = Color.White;
            txtLog.Font = new Font("Consolas", 9.75F);
            txtLog.Location = new Point(316, 100);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(492, 360);
            txtLog.TabIndex = 4;
            //
            // btnSaveHistory
            //
            btnSaveHistory.Location = new Point(678, 470);
            btnSaveHistory.Name = "btnSaveHistory";
            btnSaveHistory.Size = new Size(130, 32);
            btnSaveHistory.TabIndex = 5;
            btnSaveHistory.Text = "Geçmişi Kaydet";
            btnSaveHistory.UseVisualStyleBackColor = true;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 514);
            Controls.Add(btnSaveHistory);
            Controls.Add(txtLog);
            Controls.Add(lblLog);
            Controls.Add(lstClients);
            Controls.Add(lblClients);
            Controls.Add(lblIp);
            Controls.Add(lblStatus);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chat Sunucusu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPort;
        private TextBox txtPort;
        private Button btnStart;
        private Button btnStop;
        private Label lblStatus;
        private Label lblIp;
        private Label lblClients;
        private ListBox lstClients;
        private Label lblLog;
        private TextBox txtLog;
        private Button btnSaveHistory;
    }
}
