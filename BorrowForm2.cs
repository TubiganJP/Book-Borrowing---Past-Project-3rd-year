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
    public partial class BorrowForm2 : Form
    {
        public static List<String> listComputer = new List<String>(); // Bago   
        public static Queue<String> oldestComputer = new Queue<String>(); //Binago 
        public static Stack<String> newestComputer = new Stack<String>(); // Binago

        public BorrowForm2()
        {
            InitializeComponent();
        }

        private void btnBorrowComputer_Click(object sender, EventArgs e)
        {
            string borrowersName = txtFullname.Text.Trim();
            string borrowersStudId = txtstudID.Text.Trim();
            string date = datetimeComputer.Text.Trim();

            string bookTitle = comboComputer.SelectedItem.ToString();
            string category = "COMPUTER";

            string borrowersInfo = $"{category},{borrowersName},{borrowersStudId},{bookTitle},{date}";
            BorrowForm.list.Add(borrowersInfo);
            BorrowForm.oldestAll.Enqueue(borrowersInfo);
            BorrowForm.newestAll.Push(borrowersInfo);


            string borrowersOrder = $"{borrowersName},{borrowersStudId},{bookTitle},{date}";
            listComputer.Add(borrowersOrder); // Bago 
            oldestComputer.Enqueue(borrowersOrder);
            newestComputer.Push(borrowersOrder);

            MainForm.availableComputerBook.Remove(bookTitle);


            MessageBox.Show("Borrowed Successfully!");
            this.Hide();
            new MainForm().Show();
        }

        private void BorrowForm2_Load(object sender, EventArgs e)
        {
            datetimeComputer.Format = DateTimePickerFormat.Custom;
            datetimeComputer.CustomFormat = "hh:mm:ss dddd MMMM dd, yyyy";
            foreach (string value in MainForm.availableComputerBook)
            {
                comboComputer.Items.Add(value);
            }

        }

        private void btncancel2_Click(object sender, EventArgs e)
        {
            new MainForm().Show();
            this.Hide();
        }
    }
}
