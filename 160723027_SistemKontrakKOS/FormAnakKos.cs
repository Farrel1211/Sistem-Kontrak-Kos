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
    public partial class FormAnakKos : Form
    {
        public FormAnakKos()
        {
            InitializeComponent();
            this.IsMdiContainer = false;
        }
        public Pengguna penggunaLogin;
        private void FormAnakKos_Load(object sender, EventArgs e)
        {
            //cek penggunalogin tdk null
            if (penggunaLogin != null)
            {
                labelUsername.Text = penggunaLogin.Username;
                //N0 itu adalah untuk format angka saldo misal klo tdk pakai jadi 1000, klo pakai jadi 1.000
                labelSaldo.Text = penggunaLogin.Saldo.ToString("N0");
            }
        }
        private void KontrakAktifToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormKontrakAktif form = new FormKontrakAktif(penggunaLogin);
            form.MdiParent = this.MdiParent;
            form.Show();
            this.Close();
        }
        private void TopUpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTopUp form = new FormTopUp();
            form.Owner = this;
            form.Show();
        }
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Close();
            FormLogin form = new FormLogin();
            form.Show();
        }
        private void ShopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormShop form = new FormShop(this.penggunaLogin);
            form.pengguna = this.penggunaLogin;
            form.Show();
            this.Close(); // Tutup FormAnakKos
        }
    }
}
