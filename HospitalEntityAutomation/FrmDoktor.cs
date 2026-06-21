using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HospitalEntityAutomation
{
    public partial class FrmDoktor : Form
    {
        public FrmDoktor()
        {
            InitializeComponent();
        }
        // ENTITY FRAMEWORK DB CONTEXT
        // Veritabanı bağlantısını EF üzerinden yönetir
        HospitalEfAutomationEntities con = new HospitalEfAutomationEntities();
        // DOKTOR LİSTELEME
        // Doktorlar tablosundan verileri çekip DataGridView'e basar
        public void Listele()
        {
            var liste = con.Doktorlars.Select(x => new
            {
                x.DoktorId,
                x.AdSoyad,
                x.Brans,
                x.Yas,
                x.DiplomaNo,
                x.PoliklinikId
            }).ToList();

            dataGridView1.DataSource = liste;
        }
        // FORM LOAD
        // Poliklinik combobox doldurulur (EF ile)
        private void FrmDoktor_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = con.Polikliniklers.ToList();
            comboBox1.DisplayMember = "PoliklinikAd";
            comboBox1.ValueMember = "PoliklinikId";
        }
        // GRID SATIR SEÇİMİ
        // Seçilen doktor bilgilerini textboxlara aktarır
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridView1.CurrentRow;
            textBox1.Tag = row.Cells["DoktorId"].Value.ToString();
            textBox1.Text = row.Cells["AdSoyad"].Value.ToString();
            textBox2.Text = row.Cells["Brans"].Value.ToString();
            textBox3.Text = row.Cells["Yas"].Value.ToString();
            textBox4.Text = row.Cells["DiplomaNo"].Value.ToString(); 
            comboBox1.SelectedValue = row.Cells["PoliklinikId"].Value;
        }
        // BUTON 1 - LİSTELE
        private void button1_Click(object sender, EventArgs e)
        {
            Listele();
        }
        // BUTON 2 - DOKTOR EKLE (EF INSERT)
        private void button2_Click(object sender, EventArgs e)
        {
            Doktorlar d = new Doktorlar();

            d.AdSoyad = textBox1.Text;
            d.Brans = textBox2.Text;
            d.Yas = Convert.ToInt32(textBox3.Text);
            d.DiplomaNo = textBox4.Text;

            d.PoliklinikId = Convert.ToInt32(comboBox1.SelectedValue);

            con.Doktorlars.Add(d);
            con.SaveChanges();
            Listele();

        }
        // BUTON 4 - DOKTOR GÜNCELLEME
        private void button4_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(textBox1.Tag);

            var guncelle = con.Doktorlars.FirstOrDefault(x => x.DoktorId == id);

            guncelle.AdSoyad = textBox1.Text;
            guncelle.Brans = textBox2.Text;
            guncelle.Yas = Convert.ToInt32(textBox3.Text);
            guncelle.DiplomaNo = textBox4.Text;
            guncelle.PoliklinikId = Convert.ToInt32(comboBox1.SelectedValue);

            con.SaveChanges();
            Listele();


        }
        // BUTON 5 - DOKTOR ARAMA
        private void button5_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = con.Doktorlars.Where(x => x.AdSoyad.ToLower().Contains(textBox1.Text)).ToList();
        }
        // BUTON 3 - DOKTOR SİLME
        private void button3_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(textBox1.Tag);
            var delete = con.Doktorlars.FirstOrDefault(x => x.DoktorId == id);

            con.Doktorlars.Remove(delete);
            con.SaveChanges();
            Listele();
        }

        private void polikliniklerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPoliklinik frm = new FrmPoliklinik();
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
