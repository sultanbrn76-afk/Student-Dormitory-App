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
    public partial class FrmBolumler : Form
    {
        SqlBaglantim bgl = new SqlBaglantim();
        public FrmBolumler()
        {
            InitializeComponent();
        }
        
        private void FrmBolumler_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'yurtKayıtDBDataSet.Bolumler' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.bolumlerTableAdapter.Fill(this.yurtKayıtDBDataSet.Bolumler);

        }

        private void pcbBolumEkle_Click(object sender, EventArgs e)
        {
            try
            {
                
                SqlCommand komut1 = new SqlCommand("insert into Bolumler (BolumAd) values (@p1)", bgl.baglanti());
                komut1.Parameters.AddWithValue("@p1", txtBolumlerAd.Text);
                komut1.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("Bölüm eklendi");
                this.bolumlerTableAdapter.Fill(this.yurtKayıtDBDataSet.Bolumler);
            }
            catch(Exception)
            {
                MessageBox.Show("hata oluştu yeniden dene");
            }

        }

        private void pcbBolumSil_Click(object sender, EventArgs e)
        {
            try
            {
               
                SqlCommand komut2 = new SqlCommand("delete from Bolumler where Bolumid=@p1", bgl.baglanti());
                komut2.Parameters.AddWithValue("@p1", txtBolumid.Text);
                komut2.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("başarıyla silindi");
                this.bolumlerTableAdapter.Fill(this.yurtKayıtDBDataSet.Bolumler);

            }
            catch(Exception)
            {
                MessageBox.Show("hata, işlem gerçekleşmedi");
            }
        }
        int secilen;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string id, bolumlerad;
            secilen = dataGridView1.SelectedCells[0].RowIndex;
            id = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            bolumlerad = dataGridView1.Rows[secilen].Cells[1].Value.ToString();

            txtBolumid.Text = id;
            txtBolumlerAd.Text = bolumlerad;
        }

        private void pcbBolumDuzenle_Click(object sender, EventArgs e)
        {
            try
            {
                
                SqlCommand komut2 = new SqlCommand("update Bolumler Set BolumAd=@p1 where bolumid=@p2", bgl.baglanti());
                komut2.Parameters.AddWithValue("@p2",txtBolumid.Text)  ;
                komut2.Parameters.AddWithValue("@p1", txtBolumlerAd.Text);
                komut2.ExecuteNonQuery();
                bgl.baglanti().Close();
                MessageBox.Show("Güncellendi");
                this.bolumlerTableAdapter.Fill(this.yurtKayıtDBDataSet.Bolumler);
            }
            catch (Exception)
            {
                MessageBox.Show("Hata işlem gerçekleşmedi");
            }
        }
    }
}
