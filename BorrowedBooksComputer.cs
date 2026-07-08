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
    public partial class BorrowedBooksComputer : Form
    {
        public BorrowedBooksComputer()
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
            new BorrowedBooksScience().Show();
            this.Close();
        }

        private void btnBorrowedComputerTech_Click(object sender, EventArgs e)
        {
            
 
        }

        private void btnBorrowedLiterature_Click(object sender, EventArgs e)
        {
            new BorrowedBooksLiterature().Show();
            this.Close();
        }

        private void btnsearchBorrowedComputer_Click(object sender, EventArgs e)
        {
            string search = txtsearchBorrowedComputer.Text.ToLower();
            foreach (DataGridViewRow row in tblBorrowedComputer.Rows)
            {

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(search))
                    {
                        row.Selected = true;

                        tblBorrowedComputer.FirstDisplayedScrollingRowIndex = row.Index;
                        return;
                    }
                }
            }
            MessageBox.Show("No matching row found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnNewestComputer_Click(object sender, EventArgs e)
        {
            tblBorrowedComputer.Rows.Clear();
            foreach (string borrowersOrder in BorrowForm2.newestComputer)
            {
                string[] data = borrowersOrder.Split(',');
                tblBorrowedComputer.Rows.Add(data);
            }
        }

        private void btnOldestComputer_Click(object sender, EventArgs e)
        {
            tblBorrowedComputer.Rows.Clear();
            foreach (string borrowersOrder in BorrowForm2.oldestComputer)
            {
                string[] data = borrowersOrder.Split(',');
                tblBorrowedComputer.Rows.Add(data);
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            new MainForm().Show();
            this.Hide();
        }

        private void BorrowedBooksComputer_Load(object sender, EventArgs e)
        {
            tblBorrowedComputer.Rows.Clear();
            foreach (string borrowersOrder in BorrowForm2.listComputer)
            {
                string[] data = borrowersOrder.Split(',');
                tblBorrowedComputer.Rows.Add(data);
            }
        }
    }
}
