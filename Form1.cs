using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi _ceviriServisi = new CeviriServisi();

        public Form1()
        {
            InitializeComponent();
            DilleriYukle();
            btnCevir.Click += btnCevir_Click;
            btnTemizle.Click += btnTemizle_Click;
        }

        private void DilleriYukle()
        {
            IReadOnlyList<DilSecenegi> diller = _ceviriServisi.DesteklenenDilleriGetir();

            cmbKaynakDil.DataSource = new List<DilSecenegi>(diller);
            cmbKaynakDil.DisplayMember = nameof(DilSecenegi.Ad);
            cmbKaynakDil.ValueMember = nameof(DilSecenegi.Kod);
            cmbKaynakDil.SelectedValue = "tr";

            cmbHedefDil.DataSource = new List<DilSecenegi>(diller);
            cmbHedefDil.DisplayMember = nameof(DilSecenegi.Ad);
            cmbHedefDil.ValueMember = nameof(DilSecenegi.Kod);
            cmbHedefDil.SelectedValue = "en";
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            txtGirdi.Clear();
            txtCikti.Clear();
            lblDurum.ForeColor = Color.FromArgb(224, 247, 250);
            lblDurum.Text = "Alanlar temizlendi. Hazır.";
            txtGirdi.Focus();
        }

        private async void btnCevir_Click(object? sender, EventArgs e)
        {
            string kaynakKod = cmbKaynakDil.SelectedValue?.ToString() ?? "tr";
            string hedefKod = cmbHedefDil.SelectedValue?.ToString() ?? "en";

            btnCevir.Enabled = false;
            btnTemizle.Enabled = false;
            cmbKaynakDil.Enabled = false;
            cmbHedefDil.Enabled = false;
            txtCikti.Clear();
            lblDurum.ForeColor = Color.FromArgb(224, 247, 250);
            lblDurum.Text = "Çeviri yapılıyor, lütfen bekleyin...";

            try
            {
                string sonuc = await _ceviriServisi.CevirAsync(txtGirdi.Text, kaynakKod, hedefKod);
                txtCikti.Text = sonuc;
                lblDurum.ForeColor = Color.FromArgb(128, 203, 196);
                lblDurum.Text = "Çeviri tamamlandı.";
            }
            catch (Exception ex)
            {
                lblDurum.ForeColor = Color.FromArgb(255, 183, 77);
                lblDurum.Text = "Hata: " + ex.Message;
                MessageBox.Show(ex.Message, "Bilgilendirme / Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnCevir.Enabled = true;
                btnTemizle.Enabled = true;
                cmbKaynakDil.Enabled = true;
                cmbHedefDil.Enabled = true;
            }
        }
    }
}