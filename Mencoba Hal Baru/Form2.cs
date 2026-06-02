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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text;
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(txtNama.Text) && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Mohon isi semua kolom!");
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("Tolong isi dahulu nama nya");
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tolong isi dahulu password nya");
                return;
            }
            else
            {
                for (int i = 0; i < Program.UserCount; i++)
                {
                    if (Program.usernames[i] == nama && Program.passwords[i] == password)
                    {
                        Form4 form4 = new Form4();
                        form4.Show();
                        this.Hide();
                        return;
                    }
                }

            }

            MessageBox.Show("Login Gagal! Username atau password salah.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void Form2_Colsed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
