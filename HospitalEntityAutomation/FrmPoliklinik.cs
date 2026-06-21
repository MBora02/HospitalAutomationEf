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
    public partial class FrmPoliklinik : Form
    {
        public FrmPoliklinik()
        {
            InitializeComponent();
        }
        HospitalEfAutomationEntities con = new HospitalEfAutomationEntities();
        public void Listele()
        {
            var liste = con.Polikliniklers.Select(x => new
            {
                x.PoliklinikId,
                x.PoliklinikAd,
                x.KatNo,
                x.OdaSayisi,
                x.DoktorSayisi
            }).ToList();

            dataGridView1.DataSource = liste;
        }
        private void FrmPoliklinik_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridView1.CurrentRow;
            textBox1.Tag = row.Cells["PoliklinikId"].Value.ToString();
            textBox1.Text = row.Cells["PoliklinikAd"].Value.ToString();
            textBox2.Text = row.Cells["KatNo"].Value.ToString();
            textBox3.Text = row.Cells["OdaSayisi"].Value.ToString();
            textBox4.Text = row.Cells["DoktorSayisi"].Value.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Poliklinikler poliklinikler=new Poliklinikler();
            poliklinikler.PoliklinikAd=textBox1.Text;
            poliklinikler.KatNo=Convert.ToInt32(textBox2.Text);
            poliklinikler.OdaSayisi=Convert.ToInt32(textBox3.Text);
            poliklinikler.DoktorSayisi=Convert.ToInt32(textBox4.Text);
            con.Polikliniklers.Add(poliklinikler);
            con.SaveChanges();
            Listele();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int PoliklinikId = Convert.ToInt32(textBox1.Tag);
            var delete=con.Polikliniklers.Where(m => m.PoliklinikId == PoliklinikId).FirstOrDefault();

            con.Polikliniklers.Remove(delete);
            con.SaveChanges();
            Listele();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int PoliklinikId = Convert.ToInt32(textBox1.Tag);
            var guncelle = con.Polikliniklers.Where(m => m.PoliklinikId == PoliklinikId).FirstOrDefault();

            guncelle.PoliklinikAd=textBox1.Text;
            guncelle.KatNo = Convert.ToInt32(textBox2.Text);
            guncelle.OdaSayisi = Convert.ToInt32(textBox3.Text);
            guncelle.DoktorSayisi = Convert.ToInt32(textBox4.Text);
            con.SaveChanges();
            Listele();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = con.Polikliniklers.Where(x=>x.PoliklinikAd.ToLower().Contains(textBox1.Text)).ToList();
        }

        private void doktorlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmDoktor frm=new FrmDoktor();
            frm.Show();
            this.Hide();
        }

        private void hastalarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmHasta frm = new FrmHasta();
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
