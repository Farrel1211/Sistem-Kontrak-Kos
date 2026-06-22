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
    public partial class FormIsiToken : Form
    {
        public FormIsiToken(Pengguna penggunaLogin)
        {
            InitializeComponent();
            this.pengguna = penggunaLogin;
        }

        FormShop formShop;
        Pengguna pengguna;

        private void FormIsiToken_Load(object sender, EventArgs e)
        {
            // Cek form sebelumnya adalah FormShop
            if (this.Owner is FormShop ownerForm)
            {
                formShop = ownerForm;
                pengguna = formShop.pengguna;
            }
        }
        private void buttonTopUp_Click(object sender, EventArgs e)
        {
            try
            {
                // Parsing nominal dri inputan textbox
                double nominal = double.Parse(textBoxJumlah.Text);

                // cek input nominal
                if (nominal <= 0)
                {
                    MessageBox.Show("Nominal harus lebih dari 0.");
                    return;
                }

                // cek saldo cukup
                if (pengguna.Saldo < nominal)
                {
                    MessageBox.Show("Saldo tidak mencukupi.");
                    return;
                }

                // kurangi saldo anak kos
                pengguna.KurangiSaldo(nominal);

                // tambah token sesuai dgn nominal 
                pengguna.TambahToken((int)nominal);

                // simpan transaksi ke tabel ttransaksishop
                string idTransaksi = "TS" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                TransaksiShop transaksi = new TransaksiShop(
                    idTransaksi,
                    pengguna.Nik,
                    "Token",            //  Token
                    (int)nominal        //  nominal
                );
                TransaksiShop.TambahData(transaksi);

                // smbil data pengguna terbaru dri DB supaya saldo & token update trs
                pengguna = Pengguna.AmbilData("nik", pengguna.Nik);

                // Tampilkan pesan berhasil
                MessageBox.Show("Berhasil membeli token sebesar Rp " + nominal.ToString("N0") + ".", "Informasi");

                // Sinkronisasi data ke FormShop jika kembali
                if (this.Owner is FormShop ownerForm)
                {
                    ownerForm.pengguna = pengguna;       // Update objek pengguna
                    ownerForm.UpdateTokenLabel();        // Refresh tampilan label token
                    ownerForm.Show();                    // Tampilkan kembali form toko
                }

                // Tutup form ini
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
        }
        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Owner.Show();
            this.Close();
        }
    }
}