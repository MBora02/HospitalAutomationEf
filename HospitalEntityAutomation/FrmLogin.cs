using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HospitalEntityAutomation
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }
        HospitalEfAutomationEntities con=new HospitalEfAutomationEntities();
        private bool GirisYap(string ad, string sifre)
        {
            //select * from kullanıcılar where kullaniciAdi="bora" and sifre="1234"
            var sorgu = from k in con.Kullanicilars where k.KullaniciAdi == ad && k.Sifre == sifre select k;
            if (sorgu.Any())
            {
                return true;
            }
            else { return false; }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (GirisYap(textBox1.Text, textBox2.Text))
            {
                FrmPoliklinik frmPoliklinik = new FrmPoliklinik();
                frmPoliklinik.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hatalı giriş tekrar deneyiniz.");

                textBox1.Text = "";
                textBox2.Text = "";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmRegister frmRegister = new FrmRegister();
            frmRegister.Show();
            this.Hide();
        }
    }
}
