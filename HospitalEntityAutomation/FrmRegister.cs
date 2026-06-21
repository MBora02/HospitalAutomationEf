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
    public partial class FrmRegister : Form
    {
        public FrmRegister()
        {
            InitializeComponent();
        }
        HospitalEfAutomationEntities con = new HospitalEfAutomationEntities();
        private void FrmRegister_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmLogin frmLogin = new FrmLogin();
            frmLogin.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Zorunlu alanları doldurun");
                return;
            }
            Kullanicilar kullanici = new Kullanicilar();
            kullanici.AdSoyad = textBox1.Text;
            kullanici.KullaniciAdi = textBox2.Text;
            kullanici.Sifre = textBox3.Text;
            kullanici.Mail = textBox4.Text;
            kullanici.Telefon = textBox5.Text;
            con.Kullanicilars.Add(kullanici);
            con.SaveChanges();

            FrmPoliklinik frm = new FrmPoliklinik();
            frm.Show();
            this.Hide();

        }
    }
}
