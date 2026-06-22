using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace _160723027_SistemKontrakKOS_LIB
{
    public class Kontrak
    {
        #region Data Member
        private string id;
        private string idPengguna;
        private string nomorKamar;
        private DateTime tanggalMulai;
        private DateTime tanggalSelesai;
        private string statusKontrak;
        #endregion

        #region Constructor
        public Kontrak(string id, string idPengguna, string nomorKamar,
                      DateTime tanggalMulai, DateTime tanggalSelesai, string statusKontrak)
        {
            this.Id = id;
            this.IdPengguna = idPengguna;
            this.NomorKamar = nomorKamar;
            this.TanggalMulai = tanggalMulai;
            this.TanggalSelesai = tanggalSelesai;
            this.StatusKontrak = statusKontrak;
        }

        public Kontrak()
        {
            this.id = "";
            this.idPengguna = "";
            this.nomorKamar = "";
            this.tanggalMulai = DateTime.Now;
            this.tanggalSelesai = DateTime.Now.AddMonths(1);
            this.statusKontrak = "Aktif";
        }
        #endregion

        #region Properties
        public string Id { get => id; set => id = value; }
        public string IdPengguna { get => idPengguna; set => idPengguna = value; }
        public string NomorKamar { get => nomorKamar; set => nomorKamar = value; }
        public DateTime TanggalMulai { get => tanggalMulai; set => tanggalMulai = value; }
        public DateTime TanggalSelesai { get => tanggalSelesai; set => tanggalSelesai = value; }
        public string StatusKontrak { get => statusKontrak; set => statusKontrak = value; }
        #endregion

        #region Method
        // Method utk buat kontrak baru dan simpan ke DB
        public static void BuatKontrak(Kontrak kontrak, string idAdmin)
        {
            try
            {
                string cekSql = "SELECT COUNT(*) FROM tkontrak WHERE NIK_anakKos = '" + kontrak.IdPengguna + "' AND statusKontrak = 'Aktif'";

                MySqlDataReader hasilCek = Koneksi.JalankanPerintahQuery(cekSql);

                // Cel jika hasil cek menunjukkan sudah ada kontrak aktif
                if (hasilCek.Read() && hasilCek.GetInt32(0) > 0)
                {
                    hasilCek.Close();
                    throw new Exception("Pengguna sudah memiliki kontrak aktif!");
                }
                hasilCek.Close();

                string sql = "INSERT INTO tkontrak (id, noKamar, awal, akhir, NIK_anakKos, NIK_admin, statusKontrak) VALUES ('" +
                             kontrak.Id + "', '" +
                             kontrak.NomorKamar + "', '" +
                             kontrak.TanggalMulai.ToString("yyyy-MM-dd") + "', '" +
                             kontrak.TanggalSelesai.ToString("yyyy-MM-dd") + "', '" +
                             kontrak.IdPengguna + "', '" +
                             idAdmin + "', 'Aktif')";

                Koneksi.JalankanPerintahNonQuery(sql);

                // Mengupdte status kamar jadi tdk tersedia
                Kamar.UpdateKetersediaan(kontrak.NomorKamar, false);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        // Method utk ambil satu kontrak aktif milik pengguna
        public static Kontrak AmbilKontrakAktif(string idPengguna)
        {
            string sql = "SELECT * FROM tkontrak " +
                         "WHERE NIK_anakKos = '" + idPengguna + "' " +
                         "AND statusKontrak = 'Aktif' " +
                         "LIMIT 1";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            // Cek jika ada data yang ditemukan
            if (hasil != null && hasil.Read())
            {
                Kontrak k = new Kontrak(
                    hasil.GetValue(0).ToString(),                      // id
                    hasil.GetValue(4).ToString(),                      // NIK_anakKos
                    hasil.GetValue(1).ToString(),                      // noKamar
                    DateTime.Parse(hasil.GetValue(2).ToString()),      // awal
                    DateTime.Parse(hasil.GetValue(3).ToString()),      // akhir
                    hasil.GetValue(6).ToString()                       // statusKontrak
                );

                hasil.Close();
                return k;
            }

            hasil?.Close();
            return null;
        }

        // Method utk cek apa ada kontrak aktif pengguna akan habis bulan ini
        public static bool KontrakBerakhirBulanIni(string idPengguna)
        {
            string sql = "SELECT akhir FROM tkontrak WHERE NIK_anakKos = '" + idPengguna + "' AND statusKontrak = 'Aktif'";

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            // Utk baca setiap baris hasil
            while (hasil.Read())
            {
                DateTime tanggalSelesai = DateTime.Parse(hasil.GetValue(0).ToString());

                // Cek apakah akhir kontrak berada di bulan dan tahun sekarang
                if (tanggalSelesai.Month == DateTime.Now.Month && tanggalSelesai.Year == DateTime.Now.Year)
                {
                    hasil.Close();
                    return true;
                }
            }

            hasil.Close();
            return false;
        }
        #endregion
    }
}
