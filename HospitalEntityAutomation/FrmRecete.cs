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
    public partial class FrmRecete : Form
    {
        public FrmRecete()
        {
            InitializeComponent();
        }
        HospitalEfAutomationEntities con = new HospitalEfAutomationEntities();
        public void Listele()
        {
            var liste = con.Recetelers.Select(x => new
            {
                x.ReceteId,
                x.IlacAdi,
                x.GunSayisi,
                x.GunlukDoz,
                x.Aciklama,
                x.HastaId,
                x.DoktorId
            }).ToList();

            dataGridView1.DataSource = liste;
        }
        private void FrmRecete_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = con.Hastalars.ToList();
            comboBox1.DisplayMember = "AdSoyad";
            comboBox1.ValueMember = "HastaId";

            comboBox2.DataSource = con.Doktorlars.ToList();
            comboBox2.DisplayMember = "AdSoyad";
            comboBox2.ValueMember = "DoktorId";
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridView1.CurrentRow;
            textBox1.Tag = row.Cells["ReceteId"].Value.ToString();
            textBox1.Text = row.Cells["IlacAdi"].Value.ToString();
            textBox2.Text = row.Cells["GunSayisi"].Value.ToString();
            textBox3.Text = row.Cells["GunlukDoz"].Value.ToString();
            textBox4.Text = row.Cells["Aciklama"].Value.ToString();
            var hastaId = row.Cells["HastaId"].Value;
            var doktorId = row.Cells["DoktorId"].Value;

            if (hastaId != null)
                comboBox1.SelectedValue = hastaId;

            if (doktorId != null)
                comboBox2.SelectedValue = doktorId;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Receteler r = new Receteler();

            r.IlacAdi = textBox1.Text;
            r.GunSayisi = Convert.ToInt32(textBox2.Text);
            r.GunlukDoz = Convert.ToInt32(textBox3.Text);
            r.Aciklama = textBox4.Text;
            r.HastaId = Convert.ToInt32(comboBox1.SelectedValue);
            r.DoktorId = Convert.ToInt32(comboBox2.SelectedValue);

            con.Recetelers.Add(r);
            con.SaveChanges();
            Listele();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(textBox1.Tag);
            var r = con.Recetelers.FirstOrDefault(x => x.ReceteId == id);

            r.IlacAdi = textBox1.Text;
            r.GunSayisi = Convert.ToInt32(textBox2.Text);
            r.GunlukDoz = Convert.ToInt32(textBox3.Text);
            r.Aciklama = textBox4.Text;

            r.HastaId = Convert.ToInt32(comboBox1.SelectedValue);
            r.DoktorId = Convert.ToInt32(comboBox2.SelectedValue);

            con.SaveChanges();
            Listele();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(textBox1.Tag);
            var r = con.Recetelers.FirstOrDefault(x => x.ReceteId == id);

            con.Recetelers.Remove(r);
            con.SaveChanges();
            Listele();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = con.Recetelers.Where(x => x.IlacAdi.ToLower().Contains(textBox1.Text)).ToList();
        }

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

        private void raporlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRapor frm = new FrmRapor();
            frm.Show();
            this.Hide();
        }
    }
}
