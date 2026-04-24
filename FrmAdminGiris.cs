using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YurtKayıtSistemi
{
    public partial class FrmAdminGiris : Form
    {
        public FrmAdminGiris()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if(txtKullaniciAd.Text == "admin" && txtSifre.Text=="123")
            {
                FrmAnaForm fr = new FrmAnaForm();
                fr.Show();
            }
            else
            {
                MessageBox.Show("Hatalı Giriş Yaptınız");
            }
        }
    }
}
