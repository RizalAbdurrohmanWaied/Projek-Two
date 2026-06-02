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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            TampilkanKeranjang();
        }

        private void TampilkanKeranjang()
        {
            var listKeranjang = new List<object>();
            int totalAkhir = 0;

            for (int i = 0; i < Program.KeranjangCount; i++)
            {
                int subtotal = Program.KeranjangHarga[i] * Program.KeranjangJumlah[i];
                totalAkhir += subtotal;

                listKeranjang.Add(new
                {
                    Nama = Program.KeranjangNama[i],
                    Harga = Program.KeranjangHarga[i],
                    Jumlah = Program.KeranjangJumlah[i],
                    Subtotal = subtotal
                });
            }

            dataGridView1.DataSource = listKeranjang;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Tips: Tampilkan totalAkhir di sebuah Label agar user tahu berapa yang harus dibayar
            lblTotalTagihan.Text = totalAkhir.ToString();
        }

        private void btnBayar_Click(object sender, EventArgs e)
        {
            // 1. Ambil total tagihan (bisa dari variabel atau label)
            int totalTagihan = int.Parse(lblTotalTagihan.Text);

            // 2. Ambil input uang dari TextBox
            int uangInput = 0;
            if (int.TryParse(txtUngaMasuk.Text, out uangInput))
            {
                if (uangInput >= totalTagihan)
                {
                    // 3. Hitung kembalian
                    int kembalian = uangInput - totalTagihan;
                    txtKembalian.Text = kembalian.ToString("N0"); // Format ribuan agar rapi

                    MessageBox.Show("Pembayaran Berhasil! Terima kasih sudah belanja di Shoppek.");

                    // Opsional: Kosongkan keranjang setelah bayar
                    Program.KeranjangCount = 0;
                }
                else
                {
                    MessageBox.Show("Uang kamu tidak cukup!");
                }
            }
            else
            {
                MessageBox.Show("Masukkan jumlah uang dengan angka!");
            }
        }

        private void btnKembali_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();
        }

        private void Form_Closed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
