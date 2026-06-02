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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnHasilRegister_Click(object sender, EventArgs e)
        {
            if (Program.UserCount >= Program.usernames.Length)
            {
                MessageBox.Show("data base sudah penuh");
                return;
            }

            string Username = txtRegisterNama.Text;
            string Password = txtRegisterPassword.Text;

            if (string.IsNullOrWhiteSpace(txtRegisterNama.Text) && string.IsNullOrWhiteSpace(txtRegisterPassword.Text))
            {
                MessageBox.Show("Jangan kosngkan password dan usermane nya");
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtRegisterNama.Text))
            {
                MessageBox.Show("Jangan kosoangkan username nya");
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtRegisterPassword.Text))
            {
                MessageBox.Show("jagana kosongkan password nya");
                return;
            }
            else
            {
                for (int i = 0; i < Program.UserCount; i++)
                {
                    if (Program.usernames[i] == Username)
                    {
                        MessageBox.Show("Username atau Sudah terdaftar");
                        return;
                    }
                }

                Program.usernames[Program.UserCount] = Username;
                Program.passwords[Program.UserCount] = Password;
                Program.UserCount++;

                MessageBox.Show("Registrasi berhasil! Silakan login.");

                Form2 form2 = new Form2();
                form2.Show();
                this.Hide();
                return;
            }
        }

        private void Form3_Closed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
