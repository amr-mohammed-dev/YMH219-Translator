namespace YMH219_Translator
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
            lblDurum = new Label();
            txtSonuc = new TextBox();
            btnCevir = new Button();
            txtGiris = new TextBox();
            cmbHedef = new ComboBox();
            btnDegistir = new Button();
            cmbKaynak = new ComboBox();
            lstGecmis = new ListBox();
            btnGecmisTemizle = new Button();
            SuspendLayout();
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(36, 434);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(47, 20);
            lblDurum.TabIndex = 6;
            lblDurum.Text = "Hazır.";
            // 
            // txtSonuc
            // 
            txtSonuc.Location = new Point(12, 244);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.ReadOnly = true;
            txtSonuc.Size = new Size(789, 166);
            txtSonuc.TabIndex = 7;
            // 
            // btnCevir
            // 
            btnCevir.Location = new Point(12, 209);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(789, 29);
            btnCevir.TabIndex = 8;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            // 
            // txtGiris
            // 
            txtGiris.Location = new Point(12, 36);
            txtGiris.Multiline = true;
            txtGiris.Name = "txtGiris";
            txtGiris.Size = new Size(789, 156);
            txtGiris.TabIndex = 9;
            // 
            // cmbHedef
            // 
            cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedef.FormattingEnabled = true;
            cmbHedef.Location = new Point(492, 3);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new Size(309, 28);
            cmbHedef.TabIndex = 10;
            // 
            // btnDegistir
            // 
            btnDegistir.Location = new Point(340, 2);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(146, 29);
            btnDegistir.TabIndex = 11;
            btnDegistir.Text = "⇄";
            btnDegistir.UseVisualStyleBackColor = true;
            // 
            // cmbKaynak
            // 
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.FormattingEnabled = true;
            cmbKaynak.Location = new Point(12, 2);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(322, 28);
            cmbKaynak.TabIndex = 12;
            // 
            // lstGecmis
            // 
            lstGecmis.FormattingEnabled = true;
            lstGecmis.HorizontalScrollbar = true;
            lstGecmis.Location = new Point(12, 475);
            lstGecmis.Name = "lstGecmis";
            lstGecmis.Size = new Size(640, 144);
            lstGecmis.TabIndex = 13;
            // 
            // btnGecmisTemizle
            // 
            btnGecmisTemizle.Location = new Point(675, 500);
            btnGecmisTemizle.Name = "btnGecmisTemizle";
            btnGecmisTemizle.Size = new Size(105, 45);
            btnGecmisTemizle.TabIndex = 14;
            btnGecmisTemizle.Text = "Temizle";
            btnGecmisTemizle.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 713);
            Controls.Add(btnGecmisTemizle);
            Controls.Add(lstGecmis);
            Controls.Add(cmbKaynak);
            Controls.Add(btnDegistir);
            Controls.Add(cmbHedef);
            Controls.Add(txtGiris);
            Controls.Add(btnCevir);
            Controls.Add(txtSonuc);
            Controls.Add(lblDurum);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Çok Dilli Çeviri";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblDurum;
        private TextBox txtSonuc;
        private Button btnCevir;
        private TextBox txtGiris;
        private ComboBox cmbHedef;
        private Button btnDegistir;
        private ComboBox cmbKaynak;
        private ListBox lstGecmis;
        private Button btnGecmisTemizle;
    }
}
