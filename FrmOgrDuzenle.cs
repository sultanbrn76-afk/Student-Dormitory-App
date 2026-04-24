using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YurtKayıtSistemi
{
    public partial class FrmOgrDuzenle : Form
    {
        public FrmOgrDuzenle()
        {
            InitializeComponent();
        }
        public string id, ad, soyad, TC, telefon, dogum, bolum;

        public string mail, odano, veliad, velitelefon, adres;

        SqlBaglantim bgl=new SqlBaglantim();
        
        private void FrmOgrDuzenle_Load(object sender, EventArgs e)
        {
            txtOgrid.Text = id;
            txtOgrAd.Text = ad;
            txtOgrSoyad.Text = soyad;
            mskTC.Text = TC;
            mskOgrTelefon.Text = telefon;
            mskDogum.Text = dogum;
            cmbBolum.Text= bolum;
            txtMail.Text = mail;
            cmbOdaNo.Text = odano;
            txtVeliAdSoyad.Text = veliad;
            mskVeliTelefon.Text = telefon;
            rchAdres.Text = adres;
        }
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand komut = new SqlCommand("update Ogrenci set OgrAd=@p1, OgrSoyad=@p2, OgrTC=@p3, OgrTelefon=@p4, OgrDogum=@p5, OgrBolum=@p6, OgrMail=@p7, OgrOdaNo=@p8, OgrVeliAdSoyad=@p9, OgrVeliTelefon=@p10, OgrVeliAdres=@p11 where Ogrid=@p12", bgl.baglanti());

                komut.Parameters.AddWithValue("@p1", txtOgrAd.Text);
                komut.Parameters.AddWithValue("@p2", txtOgrSoyad.Text);
                komut.Parameters.AddWithValue("@p3", mskTC.Text);
                komut.Parameters.AddWithValue("@p4", mskOgrTelefon.Text);
                komut.Parameters.AddWithValue("@p5", mskDogum.Text);
                komut.Parameters.AddWithValue("@p6", cmbBolum.Text);
                komut.Parameters.AddWithValue("@p7", txtMail.Text);
                komut.Parameters.AddWithValue("@p8", cmbOdaNo.Text);
                komut.Parameters.AddWithValue("@p9", txtVeliAdSoyad.Text);
                komut.Parameters.AddWithValue("@p10", mskVeliTelefon.Text);
                komut.Parameters.AddWithValue("@p11", rchAdres.Text);
                komut.Parameters.AddWithValue("@p12", txtOgrid.Text); // ID her zaman en sonda (WHERE şartı için)

                komut.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("Kayıt Güncellendi");
            }
            catch(Exception)
            {
                MessageBox.Show("hata! Yeniden Deneyin");
            }
        }
    }
}
