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
    public partial class FormBeliAir : Form
    {
        public FormBeliAir(Pengguna penggunaLogin)
        {
            InitializeComponent();
            this.pengguna = penggunaLogin; // menyimpan data pengguna
        }

        //inisialisasi variabel 
        FormShop formShop; // referensi ke FormShop
        Pengguna pengguna; // objek pengguna yang login
        private const int HargaGalon = 15000; // set harga tetap galon
        private void FormBeliAir_Load(object sender, EventArgs e)
        {
            // cek apakah form owner adalah FormShop
            if (this.Owner is FormShop ownerForm)
            {
                formShop = ownerForm;
                pengguna = formShop.pengguna;
            }

            // set value minimal dan default untuk numericUpDownBeliAir
            numericUpDownBeliAir.Minimum = 1;
            numericUpDownBeliAir.Value = 1;
        }
        private void buttonBeli_Click_1(object sender, EventArgs e)
        {
            try
            {
                int jumlah = (int)numericUpDownBeliAir.Value;
                double totalHarga = jumlah * HargaGalon;

                //cek pembelian galon tdk bs dibawah 1
                if (jumlah <= 0)
                {
                    MessageBox.Show("Jumlah galon harus lebih dari 0.");
                    return;
                }

                //cek jika saldo anak kos kurang dri harga 
                if (pengguna.Saldo < totalHarga)
                {
                    MessageBox.Show("Saldo tidak mencukupi.");
                    return;
                }

                // Kurangi saldo pengguna
                pengguna.KurangiSaldo(totalHarga);

                // Simpan transaksi beli air ke DB
                string idTransaksi = "TS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                TransaksiShop transaksi = new TransaksiShop(
                    idTransaksi,
                    pengguna.Nik,
                    "Galon",
                    jumlah
                );
                TransaksiShop.TambahData(transaksi);

                // Ambil ulang data pengguna terbaru
                pengguna = Pengguna.AmbilData("nik", pengguna.Nik);

                // Tampilkan informasi pembelian berhasil
                MessageBox.Show("Berhasil membeli " + jumlah + " galon seharga Rp " + totalHarga.ToString("N0") + ".", "Informasi");

                // Buka ulang FormShop dengan pengguna terbaru
                FormShop form = new FormShop(pengguna);
                form.MdiParent = this.MdiParent;
                form.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
        }
        private void buttonBack_Click_1(object sender, EventArgs e)
        {
            //Cek this.owner tdk null
            if (this.Owner != null)
            {
                this.Owner.Show(); // tampilkan kembali FormShop
            }
            this.Close(); // tutup FormBeliAir
        }
    }
}

