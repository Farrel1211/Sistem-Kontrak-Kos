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
    public partial class FormSignUp : Form
    {
        public FormSignUp()
        {
            InitializeComponent();
        }

        private void buttonTutup_Click(object sender, EventArgs e)
        {
            this.Close();
            FormLogin formLogin = new FormLogin();
            formLogin.Show();
        }

      

        private void FormSignUp_Load(object sender, EventArgs e)
        {
            
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // Ambil data dari input user
                string nik = textBoxNik.Text;
                string nama = textBoxNama.Text;
                string username = textBoxUsername.Text;
                string noHp = textBoxNotlp.Text;
                string password = textBoxPassword.Text;

                // Validasi inputan kosong
                if (nik == "" || nama == "" || username == "" || noHp == "" || password == "")
                {
                    MessageBox.Show("Semua textbox harus diisi!", "Peringatan");
                    return;
                }

                // Validasi panjang password
                if (password.Length != 8)
                {
                    MessageBox.Show("Password harus 8 karakter!", "Peringatan");
                    return;
                }

                // Buat objek Pengguna baru dengan role = "Anak Kos"
                Pengguna p = new Pengguna(nik, nama, username, noHp, password, 0, "anakKos", 0);

                // Tambahkan ke database
                Pengguna.TambahData(p);

                MessageBox.Show("Pendaftaran berhasil!", "Info");

                // Buka form login setelah berhasil daftar
                FormLogin formLogin = new FormLogin();
                formLogin.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error");
            }
        }
    }
}
