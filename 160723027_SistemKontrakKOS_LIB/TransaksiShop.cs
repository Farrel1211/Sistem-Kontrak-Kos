using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _160723027_SistemKontrakKOS_LIB
{
    public class TransaksiShop
    {
        #region Data Member
        private string id;
        private string nikPengguna;
        private string jenisProduk; // "Token" atau "Galon"
        private int jumlah;
        #endregion

        #region Constructor
        public TransaksiShop(string id, string nikPengguna, string jenisProduk, int jumlah)
        {
            this.Id = id;
            this.NikPengguna = nikPengguna;
            this.JenisProduk = jenisProduk;
            this.Jumlah = jumlah;
        }

        public TransaksiShop()
        {
            this.Id = "";
            this.NikPengguna = "";
            this.JenisProduk = "";
            this.Jumlah = 0;
        }
        #endregion

        #region Properties
        public string Id { get => id; set => id = value; }
        public string NikPengguna { get => nikPengguna; set => nikPengguna = value; }
        public string JenisProduk { get => jenisProduk; set => jenisProduk = value; }
        public int Jumlah { get => jumlah; set => jumlah = value; }
        #endregion

        #region Method
        // Method utk tambah data transaksi pada shop anakkos ke DB
        public static void TambahData(TransaksiShop ts)
        {
            try
            {
                string sql = "INSERT INTO ttransaksishop (id, tpengguna_nik, jenis, jumlah) VALUES ('" +
                             ts.Id + "', '" +
                             ts.NikPengguna + "', '" +
                             ts.JenisProduk + "', " +
                             ts.Jumlah + ")";

                Koneksi.JalankanPerintahNonQuery(sql);
            }
            catch (Exception ex)
            {
                throw new Exception("Gagal menambah transaksi shop: " + ex.Message);
            }
        }
        #endregion
    }
}
