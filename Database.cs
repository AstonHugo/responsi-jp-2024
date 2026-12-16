using System;
using System.Collections.Generic;
using Npgsql;

namespace ResponsiKaryawan
{
    public static class Database
    {
        private const string ConnString =
            "Server=localhost;Port=5432;User Id=postgres;Password=hugoaston0620;Database=responsi_karyawan";

        private static NpgsqlConnection Buka()
        {
            var conn = new NpgsqlConnection(ConnString);
            conn.Open();
            return conn;
        }

        public static List<Departemen> GetDepartemen()
        {
            var hasil = new List<Departemen>();
            using (var conn = Buka())
            using (var cmd = new NpgsqlCommand("SELECT id_dep, nama_departemen FROM departemen ORDER BY id_dep", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                    hasil.Add(new Departemen { Id = r.GetInt32(0), Nama = r.GetString(1) });
            }
            return hasil;
        }

        public static List<Jabatan> GetJabatan()
        {
            var hasil = new List<Jabatan>();
            using (var conn = Buka())
            using (var cmd = new NpgsqlCommand("SELECT id_jabatan, nama_jabatan, salary FROM jabatan ORDER BY id_jabatan", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                    hasil.Add(new Jabatan { Id = r.GetInt32(0), Nama = r.GetString(1), Salary = r.GetDecimal(2) });
            }
            return hasil;
        }

        // Read
        public static List<Karyawan> GetKaryawan()
        {
            var hasil = new List<Karyawan>();
            using (var conn = Buka())
            using (var cmd = new NpgsqlCommand("SELECT * FROM kr_select()", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    hasil.Add(new Karyawan
                    {
                        Id = r.GetString(0),
                        Nama = r.GetString(1),
                        IdDep = r.GetInt32(2),
                        NamaDep = r.GetString(3),
                        IdJabatan = r.GetInt32(4),
                        NamaJabatan = r.GetString(5),
                        Salary = r.GetDecimal(6)
                    });
                }
            }
            return hasil;
        }

        // Create
        public static void Insert(Karyawan k)
        {
            using (var conn = Buka())
            using (var cmd = new NpgsqlCommand("SELECT kr_insert(@nama, @dep, @jab)", conn))
            {
                cmd.Parameters.AddWithValue("nama", k.Nama);
                cmd.Parameters.AddWithValue("dep", k.IdDep);
                cmd.Parameters.AddWithValue("jab", k.IdJabatan);
                cmd.ExecuteScalar();
            }
        }

        // Update
        public static void Update(Karyawan k)
        {
            using (var conn = Buka())
            using (var cmd = new NpgsqlCommand("SELECT kr_update(@id, @nama, @dep, @jab)", conn))
            {
                cmd.Parameters.AddWithValue("id", k.Id);
                cmd.Parameters.AddWithValue("nama", k.Nama);
                cmd.Parameters.AddWithValue("dep", k.IdDep);
                cmd.Parameters.AddWithValue("jab", k.IdJabatan);
                cmd.ExecuteScalar();
            }
        }

        // Delete
        public static void Delete(string id)
        {
            using (var conn = Buka())
            using (var cmd = new NpgsqlCommand("SELECT kr_delete(@id)", conn))
            {
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteScalar();
            }
        }
    }
}
