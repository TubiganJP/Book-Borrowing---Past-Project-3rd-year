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
     
    public partial class MainForm : Form
    {
        private List<BorrowedBook> borrowedBooks = new List<BorrowedBook>();
        public static HashSet<string> availableScienceBook = new HashSet<string> {"Cosmos","Life 3.0","Origin of Time","Sapiens: A Brief History of Humankind","Science of Everything","The Greatest Show on Earth: The Evidence for Evolution","The November Molecule","The Science of Why","The Universe in a Nutshell","Thinking, Fast and Slow"};
        public static HashSet<string> availableLiteratureBook = new HashSet<string> { "Himaymay", "Noli Me Tangere", "One Hundred Years of Solitude", "Pride and Prejudice", "Sa mga Kuko ng Liwanag", "The Catcher in the Rye", "The Grapes of Wrath", "The Little Prince", "The Odyssey", "To Kill a Mockingbird" };
        public static HashSet<string> availableComputerBook = new HashSet<string> { "Code Complete", "Computer Systems: A Programmer's Perspective", "C# 5.0 for Dummies", "Java Illuminated", "Python Programming", "The Art of Computer Programming", "The C# Type System", "The Pragmatic Programmer", "The Soul of a New Machine", "Think Java" };
        public MainForm()
        {
            InitializeComponent();
/*            Load += MainForm_Load;


            pnlScience.Hide();
            pnlComputerTech.Hide();
            pnlLiterature.Hide();*/
        }

        public class BorrowedBook
        {
  
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
           
        }


        private void btnScience_Click(object sender, EventArgs e)
        {
            pnlScience.Visible = true;
            pnlComputerTech.Visible = false;
            pnlLiterature.Visible = false;
            pnlHide.Visible = false;
            tblScience.Rows.Clear();
            foreach (string value in availableScienceBook)
            {
                tblScience.Rows.Add(value);
            }

        }

        private void btnComputerTech_Click(object sender, EventArgs e)
        {
            
            pnlComputerTech.Visible = true; 
            tblComputerTech.Visible = true;
            btnborrow2.Visible = true;
            pnlLiterature.Visible = false;
            pnlHide.Visible = false;
            ComputerTechTable();


        }
        private void ComputerTechTable()
        {
            tblComputerTech.Rows.Clear();


            foreach (string value in availableComputerBook)
            {
                tblComputerTech.Rows.Add(value);
            }
        }

        private void btnBorrow1_Click(object sender, EventArgs e)
        {

            new MainForm().Visible = false;
            new BorrowForm().Show();
            this.Hide();

        }


    private void btnborrow2_Click(object sender, EventArgs e)
        {
            new BorrowForm2().Show();
            this.Hide();
        }

        private void btnLiterature_Click(object sender, EventArgs e)
        {
            pnlLiterature.Visible = true;
            tblLiterature.Visible = true;
            btnborrow3.Visible = true;
            pnlHide.Visible = false;
            LiteratureTable();
            
        }

        private void LiteratureTable()
        {
            tblLiterature.Rows.Clear();


            foreach (string value in availableLiteratureBook)
            {
                tblLiterature.Rows.Add(value);
            }

        }

        private void btnborrow3_Click(object sender, EventArgs e)
        {
            new BorrowForm3().Show();
            this.Hide();
        }

        private void btnBorrowed_Click(object sender, EventArgs e)
        {
            new BorrowedBooks().Show();
            this.Hide();

        }

        private void EXIT_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Hide();
        }

        private void btnsearchLiterature_Click(object sender, EventArgs e)
        {
            string search = txtsearchLiterature.Text.ToLower();
            foreach (DataGridViewRow row in tblLiterature.Rows)
            {

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(search))
                    {
                        row.Selected = true;

                        tblLiterature.FirstDisplayedScrollingRowIndex = row.Index;
                        return;
                    }
                }
            }
            MessageBox.Show("No matching row found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnaddLiterature_Click(object sender, EventArgs e)
        {
            string newItem = txtsearchLiterature.Text.Trim();

            if (!string.IsNullOrEmpty(newItem)) // To check if the input is not empty
            {

                if (!availableLiteratureBook.Contains(newItem)) // To prevent adding to the listof available books if it was already in the hashset
                {
                    tblLiterature.Rows.Add(newItem);
                    availableLiteratureBook.Add(newItem);
                    txtsearchLiterature.Clear();
                }
                else
                {
                    MessageBox.Show("This book already exists.", "Duplicate Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid item.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnremoveLiterature_Click(object sender, EventArgs e)
        {
            string removeItem = txtsearchLiterature.Text.Trim();

            if (!string.IsNullOrEmpty(removeItem))
            {
                foreach (DataGridViewRow row in tblLiterature.Rows)
                {
                    if (row.Cells[0].Value != null && row.Cells[0].Value.ToString().ToLower() == removeItem.ToLower())
                    {
                        tblLiterature.Rows.Remove(row);
                        availableLiteratureBook.Remove(removeItem);
                        txtsearchLiterature.Clear();
                        return;
                    }
                }
                MessageBox.Show("Item not found for removal.", "Removal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Please enter a valid item for removal.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsearchComputerTech_Click(object sender, EventArgs e)
        {
            string search = txtsearchComputerTech.Text.ToLower();
            foreach (DataGridViewRow row in tblComputerTech.Rows)
            {

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(search))
                    {
                        row.Selected = true;

                        tblComputerTech.FirstDisplayedScrollingRowIndex = row.Index;
                        return;
                    }
                }
            }
            MessageBox.Show("No matching row found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnaddComputerTech_Click(object sender, EventArgs e)
        {
            string newItem = txtsearchComputerTech.Text.Trim();

            if (!string.IsNullOrEmpty(newItem)) // To check if the input is not empty
            {

                if (!availableComputerBook.Contains(newItem)) // To prevent adding to the listof available books if it was already in the hashset
                {
                    tblComputerTech.Rows.Add(newItem);
                    availableComputerBook.Add(newItem);
                    txtsearchComputerTech.Clear();
                }
                else
                {
                    MessageBox.Show("This book already exists.", "Duplicate Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid item.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnremoveComputerTech_Click(object sender, EventArgs e)
        {
            string removeItem = txtsearchComputerTech.Text.Trim();

            if (!string.IsNullOrEmpty(removeItem))
            {
                foreach (DataGridViewRow row in tblComputerTech.Rows)
                {
                    if (row.Cells[0].Value != null && row.Cells[0].Value.ToString().ToLower() == removeItem.ToLower())
                    {
                        tblComputerTech.Rows.Remove(row);
                        availableComputerBook.Remove(removeItem);
                        txtsearchComputerTech.Clear();
                        return;
                    }
                }
                MessageBox.Show("Item not found for removal.", "Removal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Please enter a valid item for removal.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsearchScience_Click(object sender, EventArgs e)
        {
            string search = txtsearchScience.Text.ToLower();
            foreach (DataGridViewRow row in tblScience.Rows)
            {

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(search))
                    {
                        row.Selected = true;

                        tblScience.FirstDisplayedScrollingRowIndex = row.Index;
                        return;
                    }
                }
            }
            MessageBox.Show("No matching row found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnaddScience_Click(object sender, EventArgs e)
        {

            string newItem = txtsearchScience.Text.Trim();

            if (!string.IsNullOrEmpty(newItem)) // To check if the input is not empty
            {

                if (!availableScienceBook.Contains(newItem)) // To prevent adding to the listof available books if it was already in the hashset
                {
                    tblScience.Rows.Add(newItem);
                    availableScienceBook.Add(newItem);
                    txtsearchScience.Clear();
                }
                else
                {
                    MessageBox.Show("This book already exists.", "Duplicate Book", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid item.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnremoveScience_Click(object sender, EventArgs e)
        {
            string removeItem = txtsearchScience.Text.Trim();

            if (!string.IsNullOrEmpty(removeItem))
            {
                foreach (DataGridViewRow row in tblScience.Rows)
                {
                    if (row.Cells[0].Value != null && row.Cells[0].Value.ToString().ToLower() == removeItem.ToLower())
                    {
                        tblScience.Rows.Remove(row);
                        availableScienceBook.Remove(removeItem);
                        txtsearchScience.Clear();
                        return;
                    }
                }
                MessageBox.Show("Item not found for removal.", "Removal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Please enter a valid item for removal.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
