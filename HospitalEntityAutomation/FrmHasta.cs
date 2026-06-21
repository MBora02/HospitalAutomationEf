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
    public partial class FrmHasta : Form
    {
        public FrmHasta()
        {
            InitializeComponent();
        }
        // SQL bağlantısı
        HospitalEfAutomationEntities con = new HospitalEfAutomationEntities();

        // LİSTELEME METODU
        public void Listele()
        {
            var liste = con.Hastalars.Select(x => new
            {
                x.HastaId,
                x.AdSoyad,
                x.TcNo,
                x.Yas,
                x.Kilo,
                x.Boy
            }).ToList();

            dataGridView1.DataSource = liste;
        }
        private void FrmHasta_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridView1.CurrentRow;
            textBox1.Tag = row.Cells["HastaId"].Value.ToString();
            textBox1.Text = row.Cells["AdSoyad"].Value.ToString();
            textBox2.Text = row.Cells["TcNo"].Value.ToString();
            textBox3.Text = row.Cells["Yas"].Value.ToString();
            textBox4.Text = row.Cells["Kilo"].Value.ToString();
            textBox5.Text = row.Cells["Boy"].Value.ToString();
        }
        //EKLEME BUTONU
        private void button1_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Hastalar hastalar= new Hastalar();
            hastalar.AdSoyad = textBox1.Text;
            hastalar.TcNo = textBox2.Text;
            hastalar.Yas = Convert.ToInt32(textBox3.Text);
            hastalar.Kilo = Convert.ToInt32(textBox4.Text);
            hastalar.Boy = Convert.ToInt32(textBox5.Text);
            con.Hastalars.Add(hastalar);
            con.SaveChanges();
            Listele();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int HastaId= Convert.ToInt32(textBox1.Tag);
            var delete = con.Hastalars.Where(m => m.HastaId == HastaId).FirstOrDefault();

            con.Hastalars.Remove(delete);
            con.SaveChanges();
            Listele();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = con.Hastalars.Where(x => x.AdSoyad.ToLower().Contains(textBox1.Text)).ToList();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int HastaId = Convert.ToInt32(textBox1.Tag);
            var guncelle = con.Hastalars.Where(m => m.HastaId == HastaId).FirstOrDefault();

            guncelle.AdSoyad= textBox1.Text;
            guncelle.TcNo= textBox2.Text;
            guncelle.Yas=Convert.ToInt32(textBox3.Text);
            guncelle.Kilo=Convert.ToInt32(textBox4.Text);
            guncelle.Boy=Convert.ToInt32(textBox5.Text);
            con.SaveChanges();
            Listele();
        }

        private void doktorlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmDoktor frm=new FrmDoktor();
            frm.Show();
            this.Hide();
        }

        private void polikliniklerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPoliklinik frm = new FrmPoliklinik();
            frm.Show();
            this.Hide();
        }

        private void reçetelerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRecete frm = new FrmRecete();
            frm.Show();
            this.Hide();
        }

        private void raporlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRapor frm = new FrmRapor();
            frm.Show();
            this.Hide();
        }
    }
}
