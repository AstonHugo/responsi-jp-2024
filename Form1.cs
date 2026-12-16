using System;
using System.Windows.Forms;

namespace ResponsiKaryawan
{
    public partial class Form1 : Form
    {
        private Karyawan dipilih;

        public Form1()
        {
            InitializeComponent();

            string logo = System.IO.Path.Combine(Application.StartupPath, "logo.png");
            if (System.IO.File.Exists(logo)) picLogo.Image = System.Drawing.Image.FromFile(logo);

            dgvKaryawan.AutoGenerateColumns = false;
            TambahKolom("Id", "ID");
            TambahKolom("Nama", "Nama");
            TambahKolom("NamaDep", "Departemen");
            TambahKolom("NamaJabatan", "Jabatan");
            TambahKolom("Salary", "Gaji");
            dgvKaryawan.Columns[4].DefaultCellStyle.Format = "N0";
        }

        private void TambahKolom(string properti, string judul)
        {
            dgvKaryawan.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = properti,
                HeaderText = judul
            });
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                cmbDep.DisplayMember = "Tampilan";
                cmbDep.ValueMember = "Id";
                cmbDep.DataSource = Database.GetDepartemen();

                cmbJabatan.DisplayMember = "Tampilan";
                cmbJabatan.ValueMember = "Id";
                cmbJabatan.DataSource = Database.GetJabatan();

                Muat();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal konek database: " + ex.Message);
            }
        }

        private void Muat()
        {
            dgvKaryawan.DataSource = Database.GetKaryawan();
            dgvKaryawan.ClearSelection();
            dipilih = null;
            txtNama.Clear();
        }

        private Karyawan BacaInput()
        {
            if (cmbDep.SelectedValue == null || cmbJabatan.SelectedValue == null)
                throw new ArgumentException("Departemen dan jabatan wajib dipilih.");

            return new Karyawan
            {
                Nama = txtNama.Text,
                IdDep = (int)cmbDep.SelectedValue,
                IdJabatan = (int)cmbJabatan.SelectedValue
            };
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                Database.Insert(BacaInput());
                Muat();
                MessageBox.Show("Data berhasil ditambahkan.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal");
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dipilih == null)
            {
                MessageBox.Show("Pilih data di tabel dulu.");
                return;
            }

            try
            {
                Karyawan k = BacaInput();
                k.Id = dipilih.Id;
                Database.Update(k);
                Muat();
                MessageBox.Show("Data berhasil diubah.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dipilih == null)
            {
                MessageBox.Show("Pilih data di tabel dulu.");
                return;
            }

            var jawab = MessageBox.Show("Hapus " + dipilih.Tampilan + "?", "Konfirmasi", MessageBoxButtons.YesNo);
            if (jawab != DialogResult.Yes) return;

            try
            {
                Database.Delete(dipilih.Id);
                Muat();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal");
            }
        }

        private void dgvKaryawan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            dipilih = (Karyawan)dgvKaryawan.Rows[e.RowIndex].DataBoundItem;
            txtNama.Text = dipilih.Nama;
            cmbDep.SelectedValue = dipilih.IdDep;
            cmbJabatan.SelectedValue = dipilih.IdJabatan;
        }
    }
}
