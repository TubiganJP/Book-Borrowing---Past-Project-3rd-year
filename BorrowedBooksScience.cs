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
    public partial class BorrowedBooksScience : Form
    {
        public BorrowedBooksScience()
        {
            InitializeComponent();
        }

        private void btnBorrowedAll_Click(object sender, EventArgs e)
        {
            new BorrowedBooks().Show();
            this.Close();
        }

        private void btnBorrowedScience_Click(object sender, EventArgs e)
        {

        }

        private void btnBorrowedComputerTech_Click(object sender, EventArgs e)
        {
            new BorrowedBooksComputer().Show();
            this.Close();
        }

        private void btnBorrowedLiterature_Click(object sender, EventArgs e)
        {
            new BorrowedBooksLiterature().Show();
            this.Close();
        }

        private void btnsearchBorrowedScience_Click(object sender, EventArgs e)
        {
            string search = txtsearchBorrowedScience.Text.ToLower();
            foreach (DataGridViewRow row in tblBorrowedScience.Rows)
            {

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(search))
                    {
                        row.Selected = true;

                        tblBorrowedScience.FirstDisplayedScrollingRowIndex = row.Index;
                        return;
                    }
                }
            }
            MessageBox.Show("No matching row found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnNewestScience_Click(object sender, EventArgs e)
        {
            tblBorrowedScience.Rows.Clear();
            foreach (string borrowersOrder in BorrowForm.newestScience)
            {
                string[] data = borrowersOrder.Split(',');
                tblBorrowedScience.Rows.Add(data);
            }
        }

        private void btnOldestScience_Click(object sender, EventArgs e)
        {
            tblBorrowedScience.Rows.Clear();
            foreach (string borrowersOrder in BorrowForm.oldestScience)
            {
                string[] data = borrowersOrder.Split(',');
                tblBorrowedScience.Rows.Add(data);
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            new MainForm().Show();
            this.Hide();
        }

        private void BorrowedBooksScience_Load(object sender, EventArgs e)
        {

            tblBorrowedScience.Rows.Clear();
            foreach (string borrowersOrder in BorrowForm.listScience)
            {
                string[] data = borrowersOrder.Split(',');
                tblBorrowedScience.Rows.Add(data);
            }
        }
    }
}
