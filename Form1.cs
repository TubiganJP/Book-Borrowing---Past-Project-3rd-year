using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DSAFinalProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string[] studentID = { "0322-0457", "0322-1517", "0322-1499", "0322-1503", "0322-1509"};
            string[] passwords = { "Maki", "Patrick", "Yuki", "Jeron", "Dle" };

            string enteredStudentID = txtStudentID.Text.Trim();
            string enteredPassword = txtPassword.Text.Trim();

            bool match = false;

            for (int i = 0; i < studentID.Length; i++)
            {
                if (studentID[i] == enteredStudentID && passwords[i] == enteredPassword)
                {
                    match = true;
                    break;
                }
            }

            if (match)
            {
                new MainForm().Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("The Student ID or password you entered is incorrect.");
                txtStudentID.Clear();
                txtPassword.Clear();
                txtStudentID.Focus();
            }
        }

        private void lblClear_Click(object sender, EventArgs e)
        {
            txtStudentID.Clear();
            txtPassword.Clear();
            txtStudentID.Focus();
        }

        private void lblExit_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.GetCurrentProcess().Kill();
            Application.Exit();
            this.Close();
        }
    }
}
