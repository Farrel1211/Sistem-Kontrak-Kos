using _160723027_SistemKontrakKOS_LIB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _160723027_SistemKontrakKOS
{
    public partial class FormShop : Form
    {
        public Pengguna pengguna;
        public FormShop(Pengguna penggunaLogin)
        {
            InitializeComponent();
            this.pengguna = penggunaLogin;
        }
        private void FormShop_Load(object sender, EventArgs e)
        {
            UpdateTokenLabel(); // Tampilkan jumlah token terbaru
        }
        private void IsiTokenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormIsiToken form = new FormIsiToken(this.pengguna); // kirim data pengguna
            form.Owner = this;
            form.MdiParent = this.MdiParent;
            form.Show();
            this.Hide(); // disembunyikan agar context Owner tetap terjaga
        }
        private void BeliAirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormBeliAir form = new FormBeliAir(this.pengguna);
            form.Owner = this; // penting agar bisa kembali ke FormShop
            form.MdiParent = this.MdiParent;
            form.Show();
            this.Hide(); // gunakan Hide bukan Close agar bisa kembali
        }
        private void buttonBack_Click(object sender, EventArgs e)
        {
            FormAnakKos form = new FormAnakKos();
            form.penggunaLogin = this.pengguna;
            form.Show();
            this.Close();
        }
        // Method utk update label token dri data terbaru dri DB
        public void UpdateTokenLabel()
        {
            if (pengguna == null)
            {
                MessageBox.Show("Data pengguna belum tersedia.", "Error");
                return;
            }

            // Ambil data terbaru dari DB agar token sinkron
            Pengguna dataBaru = Pengguna.AmbilData("nik", pengguna.Nik);
            if (dataBaru != null)
            {
                pengguna = dataBaru;
                labelToken.Text = pengguna.Token.ToString("N0"); 
            }
            else
            {
                MessageBox.Show("Pengguna tidak ditemukan di database.", "Error");
            }
        }

    }
}
