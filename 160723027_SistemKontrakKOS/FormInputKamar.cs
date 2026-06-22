using _160723027_SistemKontrakKOS_LIB;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace _160723027_SistemKontrakKOS
{
    public partial class FormInputKamar : Form
    {
        private FormAdmin formAdmin;

        public FormInputKamar(FormAdmin formAdmin)
        {
            InitializeComponent();
            this.formAdmin = formAdmin;
        }
        private void FormInputDataKamar_Load(object sender, EventArgs e)
        {
            //Agar combobox tdk bs diketik
            comboBoxStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBoxStatus.Items.Clear();

            //add status tersedia, tdk
            comboBoxStatus.Items.Add("Tersedia");
            comboBoxStatus.Items.Add("Tidak");
            comboBoxStatus.SelectedIndex = -1; // Awalnya tidak ada yang dipilih
        }
        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                // Cek agar txtbox tdk kosong
                if (textBoxNoKamar.Text == "")
                {
                    MessageBox.Show("Nomor kamar tidak boleh kosong.", "Validasi");
                    return;
                }

                // Ambil value dri txtbox
                string noKamar = textBoxNoKamar.Text;

                // Inisialisasi utk mendeteksi karakter yg bkn angka
                bool adaBukanAngka = false;

                // Cek karakter angka/ bukan
                for (int i = 0; i < noKamar.Length; i++)
                {
                    char c = noKamar[i];
                    if (c < '0' || c > '9') // jika bkn angka 1-9
                    {
                        adaBukanAngka = true;
                        break;
                    }
                }

                // Jika ada karakter bkn angka, tampilkan pesan error
                if (adaBukanAngka == true)
                {
                    MessageBox.Show("Nomor kamar hanya boleh angka.", "Validasi");
                    return;
                }

                // Cek jika harga kosong
                if (textBoxHarga.Text == "")
                {
                    MessageBox.Show("Harga tidak boleh kosong.", "Validasi");
                    return;
                }

                //inisialisasi variabel harga
                double harga = 0;

                // parsing harga dari string ke double
                bool berhasilParse = double.TryParse(textBoxHarga.Text, out harga);

                // cek jika gagal parsing (bkn angka desimal)
                if (berhasilParse == false)
                {
                    MessageBox.Show("Harga harus berupa angka desimal.", "Validasi");
                    return;
                }

                // Validasi harga tidak bisa isinya negatif
                if (harga < 0)
                {
                    MessageBox.Show("Harga tidak boleh negatif.", "Validasi");
                    return;
                }

                // Cek jika status belum dipilih di ComboBox
                if (comboBoxStatus.SelectedIndex == -1)
                {
                    MessageBox.Show("Pilih status kamar terlebih dahulu.", "Validasi");
                    return;
                }

                // Cek jika nomor kamar sdh dipakai sebelumnya
                Kamar cekKamar = Kamar.AmbilData(textBoxNoKamar.Text);
                if (cekKamar != null)
                {
                    MessageBox.Show("Nomor kamar sudah digunakan.", "Validasi");
                    return;
                }

                // Konversi status dari ComboBox ke bool
                bool status = comboBoxStatus.SelectedItem.ToString() == "Tersedia";

                // Buat objek Kamar berdasarkan input
                Kamar kamar = new Kamar(textBoxNoKamar.Text, harga, status);

                // Tambah data kamar ke DB
                Kamar.TambahData(kamar);

                // Tampilkan pesan berhasil
                MessageBox.Show("Data kamar berhasil ditambahkan.", "Informasi");

                this.Close();
                formAdmin.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data kamar: " + ex.Message, "Error");
            }
        }
        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
            formAdmin.Show();
        }
    }
}
