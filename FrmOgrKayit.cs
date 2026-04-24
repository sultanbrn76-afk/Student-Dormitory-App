using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
 
namespace YurtKayıtSistemi
{
    public partial class FrmOgrKayit : Form
    {
        public FrmOgrKayit()
        {
            InitializeComponent();
        }
        SqlBaglantim bgl=new SqlBaglantim();

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void FrmOgrKayit_Load(object sender, EventArgs e)
        {
            //bölümleri listeleme komutları
          
            SqlCommand komut = new SqlCommand("Select BolumAd From Bolumler", bgl.baglanti());
            SqlDataReader oku = komut.ExecuteReader();
            while (oku.Read())
            {
                cmbBolum.Items.Add(oku[0].ToString());

            }
            bgl.baglanti().Close();
            //boş odaları listeleme komutları
            
            SqlCommand komut2 = new SqlCommand("select Odano from Odalar where OdaKapasite != OdaAktif", bgl.baglanti());
            SqlDataReader oku2=komut2.ExecuteReader();
            while (oku2.Read())
            {
                cmbOdaNo.Items.Add(oku2[0].ToString());
            }
            bgl.baglanti().Close();

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            //öğrenci bilgilerinini kayıt edilme komutları
          
                
                SqlCommand komutkaydet = new SqlCommand
                    ("insert into Ogrenci(OgrAd,OgrSoyad,OgrTC,OgrTelefon,OgrDogum,OgrBolum,OgrMail,OgrOdaNo,OgrVeliAdSoyad,OgrVeliTelefon,OgrVeliAdres) values(@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11)", bgl.baglanti());
                komutkaydet.Parameters.AddWithValue("@p1", txtOgrAd.Text);
                komutkaydet.Parameters.AddWithValue("@p2", txtOgrSoyad.Text);
                komutkaydet.Parameters.AddWithValue("@p3", mskTC.Text);
                komutkaydet.Parameters.AddWithValue("@p4", mskOgrTelefon.Text);
                komutkaydet.Parameters.AddWithValue("@p5", mskDogum.Text);
                komutkaydet.Parameters.AddWithValue("@p6", cmbBolum.Text);
                komutkaydet.Parameters.AddWithValue("@p7", txtMail.Text);
                komutkaydet.Parameters.AddWithValue("@p8", cmbOdaNo.Text);
                komutkaydet.Parameters.AddWithValue("@p9", txtVeliAdiSoyadi.Text);
                komutkaydet.Parameters.AddWithValue("@p10", mskVeliTelefon.Text);
                komutkaydet.Parameters.AddWithValue("@p11", rchAdres.Text);
                komutkaydet.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("kayıt başarıyla eklendi");

                SqlCommand komut=new SqlCommand("select Ogrid from Ogrenci", bgl.baglanti());
                SqlDataReader oku = komut.ExecuteReader();
                while(oku.Read())
                {
                    label12.Text = oku[0].ToString();
                }
                bgl.baglanti().Close();



                //öğrenci borç alanı oluşturma
                SqlCommand komutKaydet2 = new SqlCommand("insert into Borclar(Ogrid,OgrAd,OgrSoyad) values(@p1,@p2,@p3)", bgl.baglanti());
                komutKaydet2.Parameters.AddWithValue("@p1", label12.Text);
                komutKaydet2.Parameters.AddWithValue("@p2", txtOgrAd.Text);
                komutKaydet2.Parameters.AddWithValue("@p3", txtOgrSoyad.Text);
                komutKaydet2.ExecuteNonQuery();
                bgl.baglanti().Close();


            
            

        }
        //Data Source=DESKTOP-SUCILQ8;Initial Catalog=YurtKayıtDB;Integrated Security=True;Trust Server Certificate=True
    }
}
 