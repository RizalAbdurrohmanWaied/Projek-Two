using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mencoba_Hal_Baru
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 
        public static string[] usernames = new string[20];
        public static string[] passwords = new string[20];
        public static int UserCount = 0;

        //data Barang 
        public static string[] NamaBarang = new string[50];
        public static int[] HargaBarang = new int[50];
        public static int BarangCount = 0;

        // --- DATA KERANJANG BELANJA ---
        public static string[] KeranjangNama = new string[50];
        public static int[] KeranjangHarga = new int[50];
        public static int[] KeranjangJumlah = new int[50];
        public static int KeranjangCount = 0;

        [STAThread]
        static void Main()
        {
            InisialisasiData();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }

        static void InisialisasiData()
        {
            NamaBarang[0] = "Sabun Mandi";
            HargaBarang[0] = 5000;

            NamaBarang[1] = "Indomie Goreng";
            HargaBarang[1] = 3500;

            NamaBarang[2] = "Kopi Susu";
            HargaBarang[2] = 4000;

            NamaBarang[3] = "pulpen";
            HargaBarang[3] = 3000;

            NamaBarang[4] = "Penghapus";
            HargaBarang[4] = 2000;

            NamaBarang[5] = "Penggaris";
            HargaBarang[5] = 4000;

            NamaBarang[6] = "Minyak";
            HargaBarang[6] = 30000;

            NamaBarang[7] = "Keju";
            HargaBarang[7] = 10000;

            NamaBarang[8] = "Sambal";
            HargaBarang[8] = 12000;

            NamaBarang[9] = "Masako";
            HargaBarang[9] = 1000;

            NamaBarang[10] = "Garam";
            HargaBarang[10] = 1000;

            NamaBarang[11] = "Telur";
            HargaBarang[11] = 3000;

            BarangCount = 11; // Beritahu sistem ada 3 barang awal
        }
    }
}
