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
    public partial class BorrowedBooks : Form
    {
        public BorrowedBooks()
        {
            InitializeComponent();

        }

        private void btnsearchBorrowedAll_Click(object sender, EventArgs e)
        {
            string search = txtsearchBorrowedAll.Text.ToLower();
            foreach (DataGridViewRow row in tblBorrowedAll.Rows)
            {

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(search))
                    {
                        row.Selected = true;

                        tblBorrowedAll.FirstDisplayedScrollingRowIndex = row.Index;
                        return;
                    }
                }
            }
            MessageBox.Show("No matching row found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNewestAll_Click(object sender, EventArgs e)
        {
            tblBorrowedAll.Rows.Clear();
            foreach (string borrowedInfo in BorrowForm.newestAll)
            {
                string[] data = borrowedInfo.Split(',');
                tblBorrowedAll.Rows.Add(data);
            }
        }

        private void btnOldestAll_Click(object sender, EventArgs e)
        {
            tblBorrowedAll.Rows.Clear();
            foreach (string borrowedInfo in BorrowForm.oldestAll)
            {
                string[] data = borrowedInfo.Split(',');
                tblBorrowedAll.Rows.Add(data);
            }
        }


        private void btnBorrowedAll_Click(object sender, EventArgs e)
        {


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

            new BorrowedBooksLiterature().Show();
            this.Close();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            new MainForm().Show();
            this.Hide();
        }

        private void BorrowedBooks_Load(object sender, EventArgs e)
        {

            foreach (string borrowedInfo in BorrowForm.list)
            {
                string[] data = borrowedInfo.Split(',');
                tblBorrowedAll.Rows.Add(data);
            }
        }
    }
}
