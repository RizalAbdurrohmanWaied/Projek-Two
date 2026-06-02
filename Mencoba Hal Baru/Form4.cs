using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mencoba_Hal_Baru
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        DataTable dtBarang = new DataTable();

        private void Form4_Load(object sender, EventArgs e)
        {
            var listTampilan = new List<object>();

            for (int i = 0; i < Program.BarangCount; i++)
            {
                // Masukkan data dari array Program ke list
                listTampilan.Add(new
                {
                    Nama = Program.NamaBarang[i],
                    Harga = Program.HargaBarang[i]
                });
            }

            // Hubungkan ke DataGridView
            dataGridView1.DataSource = listTampilan;

            // Opsional: Atur agar kolom rapi
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            Caribarang();
        }

        private void Caribarang()
        {
            string kataKunci = txtCari.Text.ToLower(); // Ubah ke huruf kecil semua agar pencarian tidak sensitif
            var hasilCari = new List<object>();

            for (int i = 0; i < Program.BarangCount; i++)
            {
                // Cek apakah nama barang mengandung kata kunci
                if (Program.NamaBarang[i].ToLower().Contains(kataKunci))
                {
                    hasilCari.Add(new
                    {
                        Nama = Program.NamaBarang[i],
                        Harga = Program.HargaBarang[i]
                    });
                }
            }

            // Update tampilan DataGridView dengan hasil yang difilter
            dataGridView1.DataSource = null; // Reset dulu agar refresh
            dataGridView1.DataSource = hasilCari;

            // Rapikan kembali kolomnya
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;   
        }

        private void btnTambahkanKeranjang_Click(object sender, EventArgs e)
        {
            // 1. Cek apakah ada baris yang dipilih di DataGridView
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // 2. Ambil data dari baris yang dipilih
                string namaPilihan = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                int hargaPilihan = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[1].Value);

                // 3. Ambil jumlah dari NumericUpDown
                int jumlahBeli = (int)numericUpDown1.Value;

                // 4. Simpan ke Array di Program.cs
                int index = Program.KeranjangCount;
                Program.KeranjangNama[index] = namaPilihan;
                Program.KeranjangHarga[index] = hargaPilihan;
                Program.KeranjangJumlah[index] = jumlahBeli;

                // Tambah hitungan keranjang
                Program.KeranjangCount++;

                MessageBox.Show(jumlahBeli + " " + namaPilihan + " berhasil masuk keranjang!");

                // Reset NumericUpDown ke 1 setelah berhasil tambah
                numericUpDown1.Value = 1;
            }
            else
            {
                MessageBox.Show("Silakan pilih barang di tabel terlebih dahulu.");
            }
        }

        private void btnKeranjang_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5(); 
            form5.Show();
            this.Hide();
        }

        private void Form4_Closed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
