namespace WFA25110601
{
    partial class FrmMinimalDolgozat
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
            txtNev = new TextBox();
            nudKor = new NumericUpDown();
            cbxSzak = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnHozzaad = new Button();
            btnTorles = new Button();
            btnOsszesTorles = new Button();
            lsbxDiakok = new ListBox();
            lblDiakokSzama = new Label();
            ((System.ComponentModel.ISupportInitialize)nudKor).BeginInit();
            SuspendLayout();
            // 
            // txtNev
            // 
            txtNev.Location = new Point(12, 44);
            txtNev.Name = "txtNev";
            txtNev.Size = new Size(221, 23);
            txtNev.TabIndex = 0;
            // 
            // nudKor
            // 
            nudKor.Location = new Point(12, 106);
            nudKor.Name = "nudKor";
            nudKor.Size = new Size(221, 23);
            nudKor.TabIndex = 1;
            // 
            // cbxSzak
            // 
            cbxSzak.FormattingEnabled = true;
            cbxSzak.Items.AddRange(new object[] { "Egészségügy", "Informatika", "Sport" });
            cbxSzak.Location = new Point(12, 168);
            cbxSzak.Name = "cbxSzak";
            cbxSzak.Size = new Size(221, 23);
            cbxSzak.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 26);
            label1.Name = "label1";
            label1.Size = new Size(29, 15);
            label1.TabIndex = 3;
            label1.Text = "név:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 88);
            label2.Name = "label2";
            label2.Size = new Size(27, 15);
            label2.TabIndex = 3;
            label2.Text = "kor:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 150);
            label3.Name = "label3";
            label3.Size = new Size(32, 15);
            label3.TabIndex = 3;
            label3.Text = "szak:";
            // 
            // btnHozzaad
            // 
            btnHozzaad.AutoSize = true;
            btnHozzaad.Location = new Point(12, 230);
            btnHozzaad.Name = "btnHozzaad";
            btnHozzaad.Size = new Size(71, 25);
            btnHozzaad.TabIndex = 4;
            btnHozzaad.Text = "hozzáadás";
            btnHozzaad.UseVisualStyleBackColor = true;
            // 
            // btnTorles
            // 
            btnTorles.AutoSize = true;
            btnTorles.Location = new Point(93, 230);
            btnTorles.Name = "btnTorles";
            btnTorles.Size = new Size(46, 25);
            btnTorles.TabIndex = 4;
            btnTorles.Text = "törlés";
            btnTorles.UseVisualStyleBackColor = true;
            // 
            // btnOsszesTorles
            // 
            btnOsszesTorles.AutoSize = true;
            btnOsszesTorles.Location = new Point(145, 230);
            btnOsszesTorles.Name = "btnOsszesTorles";
            btnOsszesTorles.Size = new Size(88, 25);
            btnOsszesTorles.TabIndex = 4;
            btnOsszesTorles.Text = "összes törlése";
            btnOsszesTorles.UseVisualStyleBackColor = true;
            // 
            // lsbxDiakok
            // 
            lsbxDiakok.FormattingEnabled = true;
            lsbxDiakok.Location = new Point(256, 26);
            lsbxDiakok.Name = "lsbxDiakok";
            lsbxDiakok.Size = new Size(185, 274);
            lsbxDiakok.TabIndex = 5;
            // 
            // lblDiakokSzama
            // 
            lblDiakokSzama.Location = new Point(12, 278);
            lblDiakokSzama.Name = "lblDiakokSzama";
            lblDiakokSzama.Size = new Size(221, 22);
            lblDiakokSzama.TabIndex = 6;
            lblDiakokSzama.Text = "#hozzáadott diákok száma#";
            lblDiakokSzama.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(453, 319);
            Controls.Add(lblDiakokSzama);
            Controls.Add(lsbxDiakok);
            Controls.Add(btnOsszesTorles);
            Controls.Add(btnTorles);
            Controls.Add(btnHozzaad);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cbxSzak);
            Controls.Add(nudKor);
            Controls.Add(txtNev);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)nudKor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNev;
        private NumericUpDown nudKor;
        private ComboBox cbxSzak;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnHozzaad;
        private Button btnTorles;
        private Button btnOsszesTorles;
        private ListBox lsbxDiakok;
        private Label lblDiakokSzama;
    }
}
