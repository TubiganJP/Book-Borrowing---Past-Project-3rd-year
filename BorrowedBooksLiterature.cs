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
    public partial class BorrowedBooksLiterature : Form
    {
        public BorrowedBooksLiterature()
        {
            InitializeComponent();
        }

        private void btnsearchBorrowedLiterature_Click(object sender, EventArgs e)
        {
            string search = txtsearchBorrowedLiterature.Text.ToLower();
            foreach (DataGridViewRow row in tblBorrowedLiterature.Rows)
            {

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(search))
                    {
                        row.Selected = true;

                        tblBorrowedLiterature.FirstDisplayedScrollingRowIndex = row.Index;
                        return;
                    }
                }
            }
            MessageBox.Show("No matching row found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnNewestLiterature_Click(object sender, EventArgs e)
        {
            tblBorrowedLiterature.Rows.Clear();
            foreach (string borrowersOrder in BorrowForm3.newestLiterature)
            {
                string[] data = borrowersOrder.Split(',');
                tblBorrowedLiterature.Rows.Add(data);
            }
        }

        private void btnOldestLiterature_Click(object sender, EventArgs e)
        {
            tblBorrowedLiterature.Rows.Clear();
            foreach (string borrowersOrder in BorrowForm3.oldestLiterature)
            {
                string[] data = borrowersOrder.Split(',');
                tblBorrowedLiterature.Rows.Add(data);
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            new MainForm().Show();
            this.Close();
        }

        private void btnBorrowedAll_Click(object sender, EventArgs e)
        {
            new BorrowedBooks().Show();
            this.Close();
        }

        private void btnBorrowedScience_Click(object sender, EventArgs e)
        {
            new BorrowedBooksScience().Show();
            this.Close();
        }

        private void btnBorrowedComputerTech_Click(object sender, EventArgs e)
        {
            new BorrowedBooksComputer().Show();
            this.Close();
        }

        private void btnBorrowedLiterature_Click(object sender, EventArgs e)
        {

        }

        private void BorrowedBooksLiterature_Load(object sender, EventArgs e)
        {

            tblBorrowedLiterature.Rows.Clear();
            foreach (string borrowersOrder in BorrowForm3.listLiterature)
            {
                string[] data = borrowersOrder.Split(',');
                tblBorrowedLiterature.Rows.Add(data);
            }
        }
    }
}
