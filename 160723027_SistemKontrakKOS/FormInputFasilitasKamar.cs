using _160723027_SistemKontrakKOS_LIB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _160723027_SistemKontrakKOS
{
    public partial class FormInputFasilitasKamar : Form
    {
        private FormAdmin formAdmin;
        public FormInputFasilitasKamar(FormAdmin formAdmin)
        {
            InitializeComponent();
            this.formAdmin = formAdmin;
        }

        // list kamar dan fasilitas dari DB
        private List<Kamar> listKamar;
        private List<Fasilitas> listFasilitas;
        private void FormInputFasilitasKamar_Load(object sender, EventArgs e)
        {
            //set combobox biar tdk bisa di ketik
            comboBoxNoKamar.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFasilitas.DropDownStyle = ComboBoxStyle.DropDownList;
            try
            {
                // ambil semua data kamar dan tampilkan ke ComboBox
                listKamar = Kamar.BacaData();
                comboBoxNoKamar.Items.Clear();
                foreach (Kamar k in listKamar)
                {
                    comboBoxNoKamar.Items.Add(k); // tampilkan ke ToString()
                }

                // Ambil semua data fasilitas dan tampilkan ke ComboBox
                listFasilitas = Fasilitas.BacaData();
                comboBoxFasilitas.Items.Clear();

                // Add objek Fasilitas
                foreach (Fasilitas f in listFasilitas)
                {
                    comboBoxFasilitas.Items.Add(f); // Akan menampilkan Nama jika ToString() mengembalikan Nama
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal load data: " + ex.Message, "Error");
            }
        }
        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                // Cek pemilihan kamar
                if (comboBoxNoKamar.SelectedIndex == -1)
                {
                    MessageBox.Show("Pilih nomor kamar terlebih dahulu.", "Validasi");
                    return;
                }

                // Cek pemilihan fasilitas
                if (comboBoxFasilitas.SelectedIndex == -1)
                {
                    MessageBox.Show("Pilih fasilitas terlebih dahulu.", "Validasi");
                    return;
                }

                // Ambil dri ComboBox
                Kamar kamar = (Kamar)comboBoxNoKamar.SelectedItem;
                Fasilitas fasilitas = (Fasilitas)comboBoxFasilitas.SelectedItem;

                // Cek apakah kamar dan fasilitas sudah ada
                FasilitasKamar cek = FasilitasKamar.AmbilData(kamar.Nomor, fasilitas.Id);
                if (cek != null)
                {
                    MessageBox.Show("Fasilitas ini sudah ada pada kamar tersebut.", "Validasi");
                    return;
                }

                // Simpan data terbaru ke DB
                FasilitasKamar fk = new FasilitasKamar(kamar.Nomor, fasilitas.Id);
                FasilitasKamar.TambahFasilitasKeKamar(fk);

                MessageBox.Show("Fasilitas kamar berhasil ditambahkan.", "Informasi");

                this.Close();
                formAdmin.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data fasilitas kamar: " + ex.Message, "Error");
            }
        }
        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
            formAdmin.Show();
        }
    }
}
