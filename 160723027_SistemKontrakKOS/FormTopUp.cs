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
    public partial class FormTopUp : Form
    {
        public FormTopUp()
        {
            InitializeComponent();
          
        }

        FormAnakKos formAnakKos;
        Pengguna pengguna;
       
        private void buttonBack_Click(object sender, EventArgs e)
        {
           
            this.Close();
        }

        private void FormTopUp_Load(object sender, EventArgs e)
        {
            if (this.Owner is FormAnakKos ownerForm)
            {
                formAnakKos = ownerForm;
                pengguna = formAnakKos.penggunaLogin;
            }
        }

        private void buttonTopUp_Click(object sender, EventArgs e)
        {
            try
            {
                // Parsing nominal dri TextBox
                double nominal = double.Parse(textBoxJumlah.Text);

                //cek bahwa nominal lebih dri 0
                if (nominal > 0)
                {
                    // Panggil method utk add saldo ke DB
                    Pengguna.TopUpSaldo(pengguna.Nik, nominal);

                    // Ambil ulg data pengguna terbaru dari DB
                    pengguna = Pengguna.AmbilData("nik", pengguna.Nik);
                    formAnakKos.penggunaLogin = pengguna; // Sinkronkan ulang data

                    // Update label saldo di FormAnakKos
                    formAnakKos.labelSaldo.Text = pengguna.Saldo.ToString("N0");

                    // Tampilkan pesan sukses
                    MessageBox.Show("Berhasil Top Up sebesar Rp " + nominal.ToString("N0"), "Informasi");

                    // Tampilkan kembali FormAnakKos dan close form ini
                    this.Owner.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tidak bisa melakukan TopUp dibawah Rp.1");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
