using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _160723027_SistemKontrakKOS_LIB
{
    public class FasilitasKamar
    {
        #region Data Member
        private string nomorKamar;
        private string idFasilitas;
        #endregion

        #region Constructor
        public FasilitasKamar(string nomorKamar, string idFasilitas)
        {
            this.NomorKamar = nomorKamar;
            this.IdFasilitas = idFasilitas;
        }

        public FasilitasKamar()
        {
            this.nomorKamar = "";
            this.idFasilitas = "";
        }
        #endregion

        #region Properties
        public string NomorKamar { get => nomorKamar; set => nomorKamar = value; }
        public string IdFasilitas { get => idFasilitas; set => idFasilitas = value; }
        #endregion

        #region Method
        // Method untuk tambah data fasilitas ke kamar
        public static void TambahFasilitasKeKamar(FasilitasKamar fk)
        {
            try
            {
                string sql = "INSERT INTO tfasilitaskamar (noKamar, fasilitas) VALUES ('" +
                             fk.NomorKamar + "', '" +
                             fk.IdFasilitas + "')";
                Koneksi.JalankanPerintahNonQuery(sql);
            }
            catch (Exception ex)
            {
                throw new Exception("Gagal menambah fasilitas ke kamar: " + ex.Message);
            }
        }

        // Method untuk ambil 1 data dri FasilitasKamar berdasarkan no kamar dan id fasilitas
        public static FasilitasKamar AmbilData(string nomorKamar, string idFasilitas)
        {
            string sql = "SELECT * FROM tfasilitaskamar WHERE noKamar = '" + nomorKamar +
                         "' AND fasilitas = '" + idFasilitas + "'";
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            // Cek jika ditemukan data
            if (hasil.Read())
            {
                FasilitasKamar fk = new FasilitasKamar(
                    hasil.GetValue(0).ToString(),
                    hasil.GetValue(1).ToString()
                );
                hasil.Close();
                return fk;
            }

            hasil.Close();
            return null;
        }
        #endregion
    }
}
