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
    public partial class FormKontrakAktif : Form
    {
        public Pengguna pengunaLogin;
        public FormKontrakAktif(Pengguna pengguna)
        {
            InitializeComponent();
            pengunaLogin = pengguna;
        }
        private void FormKontrakAktif_Load(object sender, EventArgs e)
        {
            try
            {
                // cek jika NIK kosong
                if (string.IsNullOrEmpty(pengunaLogin.Nik))
                {
                    MessageBox.Show("NIK pengguna tidak ditemukan. Silakan login ulang.", "Kesalahan Login");
                    this.Close();
                    return;
                }

                // ambil data kontrak aktif dari NIK pengguna
                Kontrak kontrakAktif = Kontrak.AmbilKontrakAktif(pengunaLogin.Nik);

                if (kontrakAktif != null)
                {
                    // tampilkn data kontrak aktif di label
                    labelNo.Text = kontrakAktif.NomorKamar;
                    labelMulai.Text = kontrakAktif.TanggalMulai.ToString("dd MMMM yyyy");
                    labelSelesai.Text = kontrakAktif.TanggalSelesai.ToString("dd MMMM yyyy");

                    // hitung durasi kontrak (dalam hari)
                    TimeSpan durasi = kontrakAktif.TanggalSelesai - kontrakAktif.TanggalMulai;
                    int totalHari = durasi.Days;

                    // Konversi ke jumlah bulan (1 bulan = 30 hari, dibulatkan ke atas)
                    int jumlahBulan = (int)Math.Ceiling(totalHari / 30.0);
                    if (jumlahBulan < 1)
                    {
                        jumlahBulan = 1;
                    }
                     
                    // Ambil harga kamar dri DB
                    double hargaPerBulan = 0;
                    Kamar kamar = Kamar.AmbilData(kontrakAktif.NomorKamar);

                    if (kamar != null)
                    {
                        hargaPerBulan = kamar.Harga;
                    }
                    else
                    {
                        hargaPerBulan = 500000;
                    }
                    // Hitung total biaya kontrak
                    double totalBiaya = jumlahBulan * hargaPerBulan;

                    // Tampilkan durasi dan total biaya
                    labelLama.Text = jumlahBulan + " bulan (" + totalHari + " hari)";
                    labelTotal.Text = totalBiaya.ToString("N0");
                }
                else
                {
                    // Jika tidak ditemukan kontrak aktif
                    MessageBox.Show("Tidak ada kontrak aktif untuk pengguna ini.", "Informasi");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat memuat data kontrak: " + ex.Message, "Error");
                this.Close();
            }
        }
        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormAnakKos form = new FormAnakKos();
            form.penggunaLogin = pengunaLogin;
            form.ShowDialog();
            this.Close();
        }
    }
}
