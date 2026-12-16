using System;

namespace ResponsiKaryawan
{
    public abstract class Entitas
    {
        private string nama;

        public string Nama
        {
            get { return nama; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama wajib diisi.");
                if (value.Trim().Length > 50)
                    throw new ArgumentException("Nama maksimal 50 karakter.");
                nama = value.Trim();
            }
        }

        public string Tampilan { get { return Label(); } }

        public abstract string Label();
    }

    public class Departemen : Entitas
    {
        public int Id { get; set; }

        public override string Label()
        {
            return Nama;
        }
    }

    public class Jabatan : Entitas
    {
        public int Id { get; set; }
        public decimal Salary { get; set; }

        public override string Label()
        {
            return Nama + " (Rp " + Salary.ToString("N0") + ")";
        }
    }

    public class Karyawan : Entitas
    {
        public string Id { get; set; }
        public int IdDep { get; set; }
        public string NamaDep { get; set; }
        public int IdJabatan { get; set; }
        public string NamaJabatan { get; set; }
        public decimal Salary { get; set; }

        public override string Label()
        {
            return Nama + " (" + NamaJabatan + ")";
        }
    }
}
