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
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }
        // simpan informasi pengguna yg login (dari class Pengguna)
        public Pengguna penggunaLogin;
        private void LogouttoolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            FormLogin form = new FormLogin();
            form.ShowDialog();
        }
        private void FormAdmin_Load(object sender, EventArgs e)
        {
            //cek penggunalogin tdk null
            if (penggunaLogin != null)
            {
                labelUsername.Text = penggunaLogin.Username;
            }
        }
        private void InputKontrakToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string idAdmin = penggunaLogin.Nik; // atau ambil dari objek pengguna yang sedang login
            FormInputKontrak form = new FormInputKontrak(idAdmin, this);
            this.Hide();
            form.ShowDialog();
        }
        private void InputDataFasilitasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormInputFasilitas form = new FormInputFasilitas(this);
            this.Hide();
            form.ShowDialog();
        }
        private void InputDataKamarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormInputKamar form = new FormInputKamar(this);
            this.Hide();
            form.ShowDialog();
        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        private void InputFasilitasKamartoolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormInputFasilitasKamar form = new FormInputFasilitasKamar(this);
            this.Hide();
            form.ShowDialog();
        }
    }
}
