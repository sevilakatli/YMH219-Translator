using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_Translator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlUst = null!;
        private Panel pnlOrta = null!;
        private Panel pnlAlt = null!;
        private Label lblKaynakDil = null!;
        private ComboBox cmbKaynakDil = null!;
        private Label lblHedefDil = null!;
        private ComboBox cmbHedefDil = null!;
        private Button btnCevir = null!;
        private Button btnTemizle = null!;
        private Label lblKaynakMetin = null!;
        private TextBox txtGirdi = null!;
        private Label lblHedefMetin = null!;
        private TextBox txtCikti = null!;
        private Label lblDurum = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlUst = new Panel();
            lblKaynakDil = new Label();
            cmbKaynakDil = new ComboBox();
            lblHedefDil = new Label();
            cmbHedefDil = new ComboBox();
            btnCevir = new Button();
            btnTemizle = new Button();

            pnlOrta = new Panel();
            lblKaynakMetin = new Label();
            txtGirdi = new TextBox();
            lblHedefMetin = new Label();
            txtCikti = new TextBox();

            pnlAlt = new Panel();
            lblDurum = new Label();

            SuspendLayout();

            // Form1 (Lacivert arka plan)
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 29, 54);
            ClientSize = new Size(920, 540);
            MinimumSize = new Size(760, 440);
            Name = "Form1";
            Text = "Çok Dilli Sözlük & Çeviri Uygulaması - YMH 219";

            // pnlUst (Petrol yeşili üst bar)
            pnlUst.BackColor = Color.FromArgb(14, 92, 102);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Height = 82;
            pnlUst.Padding = new Padding(16, 12, 16, 12);

            lblKaynakDil.AutoSize = true;
            lblKaynakDil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKaynakDil.ForeColor = Color.FromArgb(224, 247, 250);
            lblKaynakDil.Location = new Point(18, 12);
            lblKaynakDil.Text = "Kaynak Dil";

            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynakDil.Font = new Font("Segoe UI", 10F);
            cmbKaynakDil.Location = new Point(18, 34);
            cmbKaynakDil.Size = new Size(220, 28);

            lblHedefDil.AutoSize = true;
            lblHedefDil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblHedefDil.ForeColor = Color.FromArgb(224, 247, 250);
            lblHedefDil.Location = new Point(256, 12);
            lblHedefDil.Text = "Hedef Dil";

            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.Font = new Font("Segoe UI", 10F);
            cmbHedefDil.Location = new Point(256, 34);
            cmbHedefDil.Size = new Size(220, 28);

            btnCevir.BackColor = Color.FromArgb(24, 48, 92);
            btnCevir.FlatAppearance.BorderColor = Color.FromArgb(128, 203, 196);
            btnCevir.FlatAppearance.BorderSize = 1;
            btnCevir.FlatStyle = FlatStyle.Flat;
            btnCevir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCevir.ForeColor = Color.White;
            btnCevir.Location = new Point(496, 30);
            btnCevir.Size = new Size(135, 34);
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = false;

            btnTemizle.BackColor = Color.FromArgb(10, 56, 64);
            btnTemizle.FlatAppearance.BorderColor = Color.FromArgb(128, 203, 196);
            btnTemizle.FlatAppearance.BorderSize = 1;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.FromArgb(224, 247, 250);
            btnTemizle.Location = new Point(643, 30);
            btnTemizle.Size = new Size(135, 34);
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;

            pnlUst.Controls.Add(lblKaynakDil);
            pnlUst.Controls.Add(cmbKaynakDil);
            pnlUst.Controls.Add(lblHedefDil);
            pnlUst.Controls.Add(cmbHedefDil);
            pnlUst.Controls.Add(btnCevir);
            pnlUst.Controls.Add(btnTemizle);

            // pnlOrta (Ortada yan yana metin kutuları)
            pnlOrta.BackColor = Color.FromArgb(15, 29, 54);
            pnlOrta.Dock = DockStyle.Fill;
            pnlOrta.Padding = new Padding(18, 16, 18, 12);

            lblKaynakMetin.AutoSize = true;
            lblKaynakMetin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKaynakMetin.ForeColor = Color.FromArgb(128, 203, 196);
            lblKaynakMetin.Location = new Point(18, 14);
            lblKaynakMetin.Text = "Çevrilecek Metin";

            txtGirdi.BackColor = Color.FromArgb(24, 44, 78);
            txtGirdi.BorderStyle = BorderStyle.FixedSingle;
            txtGirdi.Font = new Font("Segoe UI", 11F);
            txtGirdi.ForeColor = Color.White;
            txtGirdi.Location = new Point(18, 40);
            txtGirdi.Multiline = true;
            txtGirdi.ScrollBars = ScrollBars.Vertical;
            txtGirdi.Size = new Size(424, 300);

            lblHedefMetin.AutoSize = true;
            lblHedefMetin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHedefMetin.ForeColor = Color.FromArgb(128, 203, 196);
            lblHedefMetin.Location = new Point(464, 14);
            lblHedefMetin.Text = "Çevrilen Metin";

            txtCikti.BackColor = Color.FromArgb(19, 68, 76);
            txtCikti.BorderStyle = BorderStyle.FixedSingle;
            txtCikti.Font = new Font("Segoe UI", 11F);
            txtCikti.ForeColor = Color.FromArgb(232, 248, 250);
            txtCikti.Location = new Point(464, 40);
            txtCikti.Multiline = true;
            txtCikti.ReadOnly = true;
            txtCikti.ScrollBars = ScrollBars.Vertical;
            txtCikti.Size = new Size(424, 300);

            pnlOrta.Controls.Add(lblKaynakMetin);
            pnlOrta.Controls.Add(txtGirdi);
            pnlOrta.Controls.Add(lblHedefMetin);
            pnlOrta.Controls.Add(txtCikti);

            // pnlAlt (En altta durum çubuğu)
            pnlAlt.BackColor = Color.FromArgb(10, 56, 64);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Height = 36;

            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 9.5F);
            lblDurum.ForeColor = Color.FromArgb(224, 247, 250);
            lblDurum.Location = new Point(18, 9);
            lblDurum.Text = "Hazır.";

            pnlAlt.Controls.Add(lblDurum);

            Controls.Add(pnlOrta);
            Controls.Add(pnlUst);
            Controls.Add(pnlAlt);

            ResumeLayout(false);
        }
    }
}