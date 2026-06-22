using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _160723027_SistemKontrakKOS_LIB
{
    public class Pengguna
    {
        #region Data Member
        private string nik;
        private string nama;
        private string username;
        private string noHp;
        private string password;
        private double saldo;
        private string role;
        private int token; // Tambahan untuk mencatat total token
        #endregion

        #region Constructor
        public Pengguna(string nik, string nama, string username, string noHp, string password, double saldo, string role, int token)
        {
            this.Nik = nik;
            this.Nama = nama;
            this.Username = username;
            this.NoHp = noHp;
            this.Password = password;
            this.Saldo = saldo;
            this.Role = role;
            this.Token = token;
        }

        // Constructor default -> langsung isi ke field agar tidak kena validasi kosong
        public Pengguna()
        {
            nik = "";
            nama = "";
            username = "";
            noHp = "";
            password = "xxxxxxxx";
            saldo = 0;
            role = "Anak Kos";
            token = 0;
        }
        #endregion

        #region Properties
        public string Nik
        {
            get => nik;
            set
            {
                if (!string.IsNullOrEmpty(value)) nik = value;
                else throw new Exception("NIK tidak boleh kosong!");
            }
        }

        public string Nama
        {
            get => nama;
            set
            {
                if (!string.IsNullOrEmpty(value)) nama = value;
                else throw new Exception("Nama tidak boleh kosong!");
            }
        }

        public string Username
        {
            get => username;
            set
            {
                if (!string.IsNullOrEmpty(value)) username = value;
                else throw new Exception("Username tidak boleh kosong!");
            }
        }

        public string NoHp
        {
            get => noHp;
            set
            {
                if (!string.IsNullOrEmpty(value) && value.Length >= 11) noHp = value;
                else throw new Exception("No HP tidak sesuai format!");
            }
        }

        public string Password
        {
            get => password;
            set
            {
                if (!string.IsNullOrEmpty(value) && value.Length == 8) password = value;
                else throw new Exception("Password harus 8 digit!");
            }
        }

        public double Saldo { get => saldo; set => saldo = value; }

        public string Role { get => role; set => role = value; }

        public int Token { get => token; set => token = value; }
        #endregion


        #region Method
        // Method utk cek login  username dan password
        public static Pengguna CekLogin(string username, string password)
        {
            string sql = $"SELECT * FROM tpengguna WHERE username = '{username}' AND password = '{password}'";
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            // Cek jika data ditemukan
            if (hasil.Read())
            {
                Pengguna p = new Pengguna(
                    hasil.GetString("nik"),
                    hasil.GetString("nama"),
                    hasil.GetString("username"),
                    hasil.GetString("telp"),
                    hasil.GetString("password"),
                    hasil.GetDouble("saldo"),
                    hasil.GetString("role"),
                    hasil.IsDBNull(hasil.GetOrdinal("token")) ? 0 : hasil.GetInt32("token")
                );
                hasil.Close();
                return p;
            }

            return null;
        }

        // Method utk tambah data pengguna baru ke DB
        public static void TambahData(Pengguna pengguna)
        {
            string sql = "INSERT INTO tpengguna (nik, nama, username, telp, password, saldo, role, token) VALUES ('" +
                         pengguna.Nik + "', '" +
                         pengguna.Nama + "', '" +
                         pengguna.Username + "', '" +
                         pengguna.NoHp + "', '" +
                         pengguna.Password + "', " +
                         pengguna.Saldo + ", '" +
                         pengguna.Role + "', " +
                         pengguna.Token + ")";
            Koneksi.JalankanPerintahNonQuery(sql);
        }

        // Method utk ambil 1 data pengguna dari kolom 
        public static Pengguna AmbilData(string kolom, string nilai)
        {
            string sql = "SELECT * FROM tpengguna WHERE " + kolom + " = '" + nilai + "'";
            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);

            if (hasil.Read())
            {
                Pengguna p = new Pengguna();
                p.Nik = hasil.GetString("nik");
                p.Nama = hasil.GetString("nama");

                // Coba ambil username, jika error berarti null
                try
                {
                    p.Username = hasil.GetString("username");
                }
                catch
                {
                    p.Username = "";
                }

                p.NoHp = hasil.GetString("telp");
                p.Password = hasil.GetString("password");
                p.Saldo = hasil.GetDouble("saldo");
                p.Role = hasil.GetString("role");

                // Coba ambil token, jika error berarti null
                try
                {
                    p.Token = hasil.GetInt32("token");
                }
                catch
                {
                    p.Token = 0;
                }

                hasil.Close();
                return p;
            }

            else
            {
                hasil.Close();
                return null;
            }
        }

        // Method utk baca semua data pengguna
        public static List<Pengguna> BacaData(string kolom = "", string nilai = "")
        {
            string sql = "SELECT * FROM tpengguna";

            // Tambahkan pengecekkan jika kolom dan nilai diisi
            if (kolom != null && kolom != "" && nilai != null && nilai != "")
            {
                sql += " WHERE " + kolom + " = '" + nilai + "'";

            }

            MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
            List<Pengguna> list = new List<Pengguna>();

            // Looping tiap hasil dan masukkan ke list
            while (hasil.Read())
            {
                int tokenValue = 0;
                try
                {
                    tokenValue = hasil.GetInt32("token"); // Jika NULL akan lempar exception
                }
                catch { tokenValue = 0; }

                Pengguna p = new Pengguna(
                    hasil.GetString("nik"),
                    hasil.GetString("nama"),
                    hasil.GetString("username"),
                    hasil.GetString("telp"),
                    hasil.GetString("password"),
                    hasil.GetDouble("saldo"),
                    hasil.GetString("role"),
                    tokenValue
                );
                list.Add(p);
            }

            return list;
        }

        // Method utk topUp saldo ke akun anak kos berdasar NIK
        public static void TopUpSaldo(string nik, double nominal)
        {
            // Ambil data anak kos dari NIK
            Pengguna penggunaLama = AmbilData("nik", nik);
            if (penggunaLama == null)
            {
                throw new Exception("Pengguna tidak ditemukan");
            }

            // Hitung saldo baru
            double saldoBaru = penggunaLama.Saldo + nominal;

            // perintah utk perbarui saldo di DB
            string sql = "UPDATE tpengguna SET saldo = " + saldoBaru.ToString().Replace(",", ".") +
                         " WHERE nik = '" + nik + "'";
            Koneksi.JalankanPerintahNonQuery(sql);
        }

        // Method utk kurangi saldo anak kos 
        public void KurangiSaldo(double nominal)
        {
            this.Saldo -= nominal; // Kurangi saldo
            string sql = $"UPDATE tpengguna SET saldo = {this.Saldo} WHERE nik = '{this.Nik}'";
            Koneksi.JalankanPerintahNonQuery(sql);
        }

        // Method utk tambah token anak kos
        public void TambahToken(int jumlah)
        {
            this.Token += jumlah; //tambah token
            string sql = $"UPDATE tpengguna SET token = {this.Token} WHERE nik = '{this.Nik}'";
            Koneksi.JalankanPerintahNonQuery(sql);
        }

        // Method overide ToString biar saat dipanggil akan tampil nama
        public override string ToString()
        {
            return this.Nama;
        }
        #endregion
    }
}
