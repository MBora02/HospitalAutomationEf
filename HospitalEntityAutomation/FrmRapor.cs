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
    public partial class FrmRapor : Form
    {
        public FrmRapor()
        {
            InitializeComponent();
        }
        HospitalEfAutomationEntities con = new HospitalEfAutomationEntities();
        private void polikliniklerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPoliklinik frm = new FrmPoliklinik();
            frm.Show();
            this.Hide();
        }

        private void doktorlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmDoktor frm = new FrmDoktor();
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

        private void button1_Click(object sender, EventArgs e)
        {
            var result = from d in con.Doktorlars
                         orderby d.Brans ascending
                         select new
                         {
                             d.AdSoyad,
                             d.Brans,
                             d.Yas,
                             d.DiplomaNo
                         };

            dataGridView1.DataSource = result.ToList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var result = from h in con.Hastalars
                         where h.Yas > 40
                         select h;

            dataGridView1.DataSource = result.ToList();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var result = from r in con.Recetelers
                         group r by r.DoktorId into grup
                         select new
                         {
                             DoktorId = grup.Key,
                             ReceteSayisi = grup.Count()
                         };

            dataGridView1.DataSource = result.ToList();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var result = from r in con.Recetelers
                         where r.IlacAdi.Contains("parol")
                         select new
                         {
                             r.IlacAdi,
                             r.GunSayisi,
                             r.GunlukDoz
                         };

            dataGridView1.DataSource = result.ToList();
        }

        private void FrmRapor_Load(object sender, EventArgs e)
        {

        }
    }
}
