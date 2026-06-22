using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _160723027_SistemKontrakKOS_LIB
{
    public class Fasilitas
    {
        #region Data Member
        private string id;
        private string nama;
        private string deskripsi;
        #endregion

        #region Constructor
        public Fasilitas(string id, string nama, string deskripsi)
        {
            this.Id = id;
            this.Nama = nama;
            this.Deskripsi = deskripsi;
        }

        public Fasilitas()
        {
            this.id = "";
            this.nama = "";
            this.deskripsi = "";
        }
        #endregion

        #region Properties
        public string Id { get => id; set => id = value; }

        public string Nama
        {
            get => nama;
            set
            {
                if (value != "")
                {
                    nama = value;
                }
                else
                {
                    throw new Exception("Nama tidak boleh kosong !");
                }
            }
        }

        public string Deskripsi
        {
            get => deskripsi;
            set => deskripsi = value;
        }
        #endregion

        #region Method
        // Method untuk menambah data fasilitas ke dlm DB
        public static void TambahData(Fasilitas fasilitas) 
        {
            try
            {
                // Perintah sql INSERT pakai properti dari objek fasilitas
                string sql = "INSERT INTO tfasilitas (nama, keterangan) VALUES ('" +
                             fasilitas.Nama + "', '" + fasilitas.Deskripsi + "')";

                // Untuk jalankan perintah sql
                Koneksi.JalankanPerintahNonQuery(sql);
            }
            catch (Exception ex)
            {
                throw new Exception("Gagal menambah fasilitas: " + ex.Message);
            }
        }

        // Method untuk baca data dri DB dan return list Fasilitas
        public static List<Fasilitas> BacaData(string kolom = "", string nilai = "")
        {
            string sql = "SELECT * FROM tfasilitas";

            //Untuk cek parameter kolom dan nilai diisi/tdk, where sebagai filter
            if (kolom != "" && nilai != "")
            {
                sql += " WHERE " + kolom + " = '" + nilai + "'";
            }

            // Untuk Menjalankan query dan simpan hasil
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            // List untuk simpan data fasilitas yang dibaca
            List<Fasilitas> listData = new List<Fasilitas>();

            // Looping untuk baca semua baris dari hasil query
            while (hasil.Read())
            {
                  listData.Add(new Fasilitas(
                    hasil.GetValue(0).ToString(), // id
                    hasil.GetValue(2).ToString(), // nama 
                    hasil.GetValue(1).ToString()  // deskripsi
                ));
            }

            // Tutup koneksi setelah selesai
            hasil.Close();

            // Return list data hasil pembacaan
            return listData;
        }

        // Method overide ToString biar saat dipanggil akan tampil nama pada combobox
        public override string ToString()
        {
            return this.Nama;
        }


        #endregion
    }
}
