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
    public partial class BorrowForm3 : Form
    {
        public static List<String> listLiterature = new List<String>(); // Bago 
        public static Queue<String> oldestLiterature = new Queue<String>(); //Binago 
        public static Stack<String> newestLiterature= new Stack<String>(); // Binago
        public BorrowForm3()
        {
            InitializeComponent();
        }

        private void btnBorrowLiterature_Click(object sender, EventArgs e)
        {
            string borrowersName = txtFullname.Text.Trim();
            string borrowersStudId = txtstudID.Text.Trim();
            string date = datetimeLiterature.Text.Trim();

            string bookTitle = comboLiterature.SelectedItem.ToString();
            string category = "LITERATURE";

            string borrowersInfo = $"{category},{borrowersName},{borrowersStudId},{bookTitle},{date}";
            BorrowForm.list.Add(borrowersInfo);
            string borrowersOrder = $"{borrowersName},{borrowersStudId},{bookTitle},{date}";
            BorrowForm.oldestAll.Enqueue(borrowersInfo);
            BorrowForm.newestAll.Push(borrowersInfo);

            listLiterature.Add(borrowersOrder); // Bago 
            MainForm.availableLiteratureBook.Remove(bookTitle);
            oldestLiterature.Enqueue(borrowersOrder);
            newestLiterature.Push(borrowersOrder);

            MessageBox.Show("Borrowed Successfully!");
            this.Hide();
            new MainForm().Show();
            new MainForm().Show();

        }

        private void BorrowForm3_Load(object sender, EventArgs e)
        {
            datetimeLiterature.Format = DateTimePickerFormat.Custom;
            datetimeLiterature.CustomFormat = "hh:mm:ss dddd MMMM dd, yyyy";
            foreach (string value in MainForm.availableLiteratureBook)
            {
                comboLiterature.Items.Add(value);
            }
        }

        private void btncancel3_Click(object sender, EventArgs e)
        {
            new MainForm().Show();
            this.Hide();
        }
    }
}
