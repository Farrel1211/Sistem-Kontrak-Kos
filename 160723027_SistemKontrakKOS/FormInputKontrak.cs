using _160723027_SistemKontrakKOS_LIB;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace _160723027_SistemKontrakKOS
{
    public partial class FormInputKontrak : Form
    {
        private string idAdmin; //simpan id admin yg login
        private List<Pengguna> listAnakKos; // List utk simpan data anak kos
        private FormAdmin formAdminSebelumnya; // Referensi ke form admin sebelumnya untuk kembali sesudah melakukan input
        public FormInputKontrak(string idAdmin, FormAdmin formAdmin)
        {
            InitializeComponent();
            this.idAdmin = idAdmin;
            this.formAdminSebelumnya = formAdmin;
        }
        private void FormInputKontrak_Load(object sender, EventArgs e)
        {
            //set combobox spy tdk bisa diketik
            comboBoxKamar.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxAnakKos.DropDownStyle = ComboBoxStyle.DropDownList;

            try
            {
                // ambil semua kamar yg tersedia dri DB
                List<Kamar> listKamar = Kamar.BacaData("status", "Tersedia");
                comboBoxKamar.Items.Clear(); 

                // add data kamar ke dlm comboBoxKamar
                foreach (Kamar k in listKamar)
                {
                    comboBoxKamar.Items.Add(k); //memanggil ToString() defaultnya adalah nomor kamar
                }

                // ambil semua pengguna yg punya role "AnakKos"
                listAnakKos = Pengguna.BacaData("role", "AnakKos");
                comboBoxAnakKos.Items.Clear(); // Bersihkan combobox

                // add data anak kos ke dalam comboBoxAnakKos
                foreach (Pengguna p in listAnakKos)
                {
                    comboBoxAnakKos.Items.Add(p); // Akan tampil nama karena method override ToString
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saat load data: " + ex.Message);
            }
        }
        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                // cek apakah anak kos dipilih
                if (comboBoxAnakKos.SelectedIndex == -1)
                {
                    MessageBox.Show("Pilih anak kos terlebih dahulu.", "Validasi");
                    return;
                }

                // cek apakah kamar dipilih
                if (comboBoxKamar.SelectedIndex == -1)
                {
                    MessageBox.Show("Pilih kamar terlebih dahulu.", "Validasi");
                    return;
                }

                // ambil objek anak kos dan kamar yang dipilih dri combobox
                Pengguna anakKos = (Pengguna)comboBoxAnakKos.SelectedItem;
                Kamar kamar = (Kamar)comboBoxKamar.SelectedItem;

                // cek ulg status kamar masih tersedia/tdk
                if (!kamar.Status)
                {
                    MessageBox.Show("Kamar sudah terisi oleh pengguna lain.", "Validasi");
                    return;
                }

                // ambil tanggal dari DateTimePicker
                DateTime tglMulai = dateTimePickerTglMulai.Value.Date;
                DateTime tglSelesai = dateTimePickerTglSelesai.Value.Date;

                // cek tanggal selesai harus lebih besar dari tanggal mulai
                if (tglMulai >= tglSelesai)
                {
                    MessageBox.Show("Tanggal selesai harus setelah tanggal mulai.", "Validasi");
                    return;
                }

                // buat ID kontrak baru secara unik dengan Guid
                string idBaru = Guid.NewGuid().ToString();

                // buat objek kontrak berdasar input
                Kontrak kontrak = new Kontrak(idBaru, anakKos.Nik, kamar.Nomor, tglMulai, tglSelesai, "Aktif");

                // simpan kontrak ke DB, dan ubah status kamar jd tdk tersedia
                Kontrak.BuatKontrak(kontrak, idAdmin);

                // Tampilkan notif berhasil
                MessageBox.Show("Kontrak berhasil disimpan.", "Informasi");

                // Kembali ke form admin
                this.Hide();
                formAdminSebelumnya.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan kontrak: " + ex.Message, "Error");
            }
        }
        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            formAdminSebelumnya.Show();
            this.Close();
        }
    }
}
