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
            SuspendLayout();
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(481, 20);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(47, 20);
            lblDurum.TabIndex = 6;
            lblDurum.Text = "Hazır.";
            lblDurum.Click += label1_Click;
            // 
            // txtSonuc
            // 
            txtSonuc.Location = new Point(439, 54);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.ReadOnly = true;
            txtSonuc.Size = new Size(125, 34);
            txtSonuc.TabIndex = 7;
            // 
            // btnCevir
            // 
            btnCevir.Location = new Point(458, 97);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(94, 29);
            btnCevir.TabIndex = 8;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            // 
            // txtGiris
            // 
            txtGiris.Location = new Point(439, 132);
            txtGiris.Multiline = true;
            txtGiris.Name = "txtGiris";
            txtGiris.Size = new Size(125, 34);
            txtGiris.TabIndex = 9;
            // 
            // cmbHedef
            // 
            cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedef.FormattingEnabled = true;
            cmbHedef.Location = new Point(429, 181);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new Size(151, 28);
            cmbHedef.TabIndex = 10;
            // 
            // btnDegistir
            // 
            btnDegistir.Location = new Point(458, 215);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(94, 29);
            btnDegistir.TabIndex = 11;
            btnDegistir.Text = "⇄";
            btnDegistir.UseVisualStyleBackColor = true;
            // 
            // cmbKaynak
            // 
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.FormattingEnabled = true;
            cmbKaynak.Location = new Point(429, 250);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(151, 28);
            cmbKaynak.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 513);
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
    }
}
