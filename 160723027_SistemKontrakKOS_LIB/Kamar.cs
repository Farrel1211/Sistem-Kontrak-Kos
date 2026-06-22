using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _160723027_SistemKontrakKOS_LIB
{
    public class Kamar
    {
        #region Data Member
        private string nomor;
        private double harga;
        private bool status;
        #endregion

        #region Constructor
        public Kamar(string nomor, double harga, bool status)
        {
            this.Nomor = nomor;
            this.Harga = harga;
            this.Status = status;
        }

        public Kamar()
        {
            this.nomor = "";
            this.harga = 0;
            this.status = true;
        }
        #endregion

        #region Properties
        public string Nomor
        {
            get => nomor;
            set
            {
                if (value != "")
                {
                    nomor = value;
                }
                else
                {
                    throw new Exception("Nomor tidak boleh kosong !");
                }
            }
        }

        public double Harga
        {
            get => harga;
            set
            {
                if (value >= 0)
                {
                    harga = value;
                }
                else
                {
                    throw new Exception("Harga tidak boleh di bawah nol !");
                }
            }
        }

        public bool Status
        {
            get => status;
            set => status = value;
        }
        #endregion

        #region Method
        // Method untuk tambah data kamar ke DB
        public static void TambahData(Kamar kamar)
        {
            try
            {
                string sql = "INSERT INTO tkamar (noKamar, harga, status) VALUES ('" +
                           kamar.Nomor + "', " + //No kamar
                           kamar.Harga + ", '" + //Harga kmr
                           (kamar.Status ? "Tersedia" : "Tidak") + "')";
                Koneksi.JalankanPerintahNonQuery(sql);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        // Method utk baca list data kamar (bisa difilter kolom dan nilainya)
        public static List<Kamar> BacaData(string kolom = "", string nilai = "")
        {
            string sql = "SELECT * FROM tkamar";

            // Cek jika kolom dan nilai tidak kosong
            if (kolom != null && kolom != "" && nilai != null && nilai != "")
            {
                sql += " WHERE " + kolom + " = '" + nilai + "'";
            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
            // List kosong buat tampung data kamar
            List<Kamar> listData = new List<Kamar>();

            // Looping hasil dari DB
            while (hasil.Read())
            {
                listData.Add(new Kamar(
                    hasil.GetValue(0).ToString(), // nomor
                    double.Parse(hasil.GetValue(1).ToString()), // harga
                    hasil.GetValue(2).ToString() == "Tersedia" // status
                ));
            }

            hasil.Close();
            return listData;
        }

        // Method utk ambil 1 data kamar berdasarkan nomor kamar
        public static Kamar AmbilData(string nomorKamar)
        {
            string sql = "SELECT * FROM tkamar WHERE noKamar = '" + nomorKamar + "'";
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            // Cek jika data ditemukan
            if (hasil.Read())
            {
                Kamar k = new Kamar();
                k.Nomor = hasil.GetValue(0).ToString();
                k.Harga = double.Parse(hasil.GetValue(1).ToString());
                k.Status = hasil.GetValue(2).ToString() == "Tersedia";

                hasil.Close();
                return k;
            }
            else
            {
                hasil.Close();
                return null;
            }
        }

        // Method utk ubah status kamar tersedia/tdk
        public static void UpdateKetersediaan(string nomorKamar, bool status)
        {
            try
            {
                string sql = "UPDATE tkamar SET status = '" + (status ? "Tersedia" : "Tidak") +
                            "' WHERE noKamar = '" + nomorKamar + "'";
                Koneksi.JalankanPerintahNonQuery(sql);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        // Method overide ToString biar saat dipanggil akan tampil nama pada combobox
        public override string ToString()
        {
            return this.Nomor;
        }
        #endregion
    }
}
