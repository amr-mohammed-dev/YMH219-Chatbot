namespace YMH219_Chatbot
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
            txtSohbet = new TextBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            lblDurum = new Label();
            btnTemizle = new Button();
            SuspendLayout();
            // 
            // txtSohbet
            // 
            txtSohbet.BackColor = SystemColors.Window;
            txtSohbet.Location = new Point(20, 20);
            txtSohbet.Multiline = true;
            txtSohbet.Name = "txtSohbet";
            txtSohbet.ReadOnly = true;
            txtSohbet.ScrollBars = ScrollBars.Vertical;
            txtSohbet.Size = new Size(745, 400);
            txtSohbet.TabIndex = 0;
            // 
            // txtMesaj
            // 
            txtMesaj.Location = new Point(20, 440);
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(550, 60);
            txtMesaj.TabIndex = 1;
            // 
            // btnGonder
            // 
            btnGonder.Location = new Point(585, 440);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(180, 60);
            btnGonder.TabIndex = 2;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(20, 520);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(44, 20);
            lblDurum.TabIndex = 3;
            lblDurum.Text = "Hazır";
            lblDurum.Click += label1_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(585, 515);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(180, 35);
            btnTemizle.TabIndex = 4;
            btnTemizle.Text = "Geçmişi Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 573);
            Controls.Add(btnTemizle);
            Controls.Add(lblDurum);
            Controls.Add(btnGonder);
            Controls.Add(txtMesaj);
            Controls.Add(txtSohbet);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sohbet Botu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSohbet;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Label lblDurum;
        private Button btnTemizle;
    }
}
