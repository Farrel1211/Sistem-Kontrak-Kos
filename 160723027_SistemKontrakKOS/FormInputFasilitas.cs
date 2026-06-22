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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _160723027_SistemKontrakKOS
{
    public partial class FormInputFasilitas : Form
    {
        private FormAdmin formAdmin;
        public FormInputFasilitas(FormAdmin formAdmin)
        {
            InitializeComponent();
            this.formAdmin = formAdmin;
        }
        private void FormInputDataFasilitas_Load(object sender, EventArgs e)
        {
            // Karena ID auto_increment, textbox ID dikosongkan dan dikunci
            textBoxID.Enabled = false;
            textBoxID.Text = "Otomatis";
        }
        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                //cek spy txtnama diisi
                if (textBoxNama.Text == "")
                {
                    MessageBox.Show("Nama fasilitas harus diisi.", "Validasi");
                    return;
                }

                string nama = textBoxNama.Text;
                string deskripsi = textBoxDeskripsi.Text;

                Fasilitas f = new Fasilitas("", nama, deskripsi);
                Fasilitas.TambahData(f);

                MessageBox.Show("Data fasilitas berhasil disimpan.", "Informasi");

                this.Close();
                formAdmin.Show(); // kembali ke FormAdmin yang lama
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data fasilitas: " + ex.Message, "Error");
            }
        }
        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
            formAdmin.Show(); // tampilkan kembali FormAdmin yang disembunyikan
        }
    }
}
