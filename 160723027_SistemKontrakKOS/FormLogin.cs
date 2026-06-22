using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _160723027_SistemKontrakKOS_LIB;


namespace _160723027_SistemKontrakKOS
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }
        FormAnakKos form = new FormAnakKos();
        Pengguna pengguna = new Pengguna();
        
        private static bool sudahCekKoneksi = false;
        private void buttonTutupLogin_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Cek koneksi hanya sekali saat aplikasi pertama kali dibuka
            if (!sudahCekKoneksi)
            {
                try
                {
                    Koneksi koneksi = new Koneksi();
                    MessageBox.Show("Koneksi Berhasil", "Informasi");
                    sudahCekKoneksi = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Koneksi gagal. Pesan kesalahan: " + ex.Message);
                }
            }
        }
        private void buttonDaftar_Click(object sender, EventArgs e)
        {
            FormSignUp frm = new FormSignUp();
            frm.Owner = this;
            this.Visible = false;
            frm.ShowDialog();
        }
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string username = textBoxUsernameLogin.Text;
            string password = textBoxPaswordLogin.Text;

            try
            {
                Pengguna pengguna = Pengguna.CekLogin(username, password);
               //cek pengguna value nya tdk null
                if (pengguna != null)
                {
                    if (pengguna.Role.ToLower() == "anakkos")
                    {
                        MessageBox.Show("Anda login sebagai Anak Kos", "Informasi");

                        if (Kontrak.KontrakBerakhirBulanIni(pengguna.Nik))
                        {
                            MessageBox.Show("Kontrak Anda akan habis pada bulan ini. Segera lakukan perpanjangan atau hubungi admin.",
                                            "Pengingat Kontrak", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                        FormAnakKos frm = new FormAnakKos();
                        frm.penggunaLogin = pengguna;
                        frm.MdiParent = this.MdiParent;
                        this.Hide();
                        frm.Show();
                    }

                    // Jika role adalah Admin
                    else if (pengguna.Role.ToLower() == "admin")
                    {
                        MessageBox.Show("Anda login sebagai Admin", "Informasi");

                        FormAdmin frm = new FormAdmin();
                        frm.penggunaLogin = pengguna;
                        frm.MdiParent = this.MdiParent;
                        this.Hide();
                        frm.Show();
                    }
                    else
                    {
                        MessageBox.Show("Role tidak dikenali: " + pengguna.Role, "Akses Ditolak");
                    }
                }
                else
                {
                    MessageBox.Show("Username atau password salah.", "Login Gagal");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
        }
    }
}
