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
    public partial class BorrowForm : Form
    {
        private DataGridView tblScience;
        public static List<String> list = new List<String>();
        public static Queue<String> oldestScience = new Queue<String>(); //Binago 
        public static Stack<String> newestScience = new Stack<String>(); // Binago
        public static Queue<String> oldestAll = new Queue<String>();// Bago 
        public static Stack<String> newestAll = new Stack<String>();// Bago 
        public static List<String> listScience = new List<String>(); // Bago

        public BorrowForm()
        {
            InitializeComponent();
        }


        private void btnBorrowForm_Click(object sender, EventArgs e)
        {

            string borrowersName = txtFullname.Text.Trim();
            string borrowersStudId = txtstudID.Text.Trim();
            string date = datetimeScience.Text.Trim();

            string bookTitle = comboScience.SelectedItem.ToString();
            string category = "SCIENCE";

            string borrowersInfo = $"{category},{borrowersName},{borrowersStudId},{bookTitle},{date}";
            string borrowersOrder = $"{borrowersName},{borrowersStudId},{bookTitle},{date}";
            list.Add(borrowersInfo);
            oldestAll.Enqueue(borrowersInfo); // Bago 
            newestAll.Push(borrowersInfo);     // Bago 
            listScience.Add(borrowersOrder); // Bago 
            newestScience.Push(borrowersOrder);
            oldestScience.Enqueue(borrowersOrder);  

            MainForm.availableScienceBook.Remove(bookTitle);

            MessageBox.Show("Borrowed Successfully!");
            this.Hide();
            new MainForm().Show();
        }
  
        private void BorrowForm_Load(object sender, EventArgs e)
        {
            datetimeScience.Format = DateTimePickerFormat.Custom;
            datetimeScience.CustomFormat = "hh:mm:ss dddd MMMM dd, yyyy";
            foreach (string value in MainForm.availableScienceBook)
            {
                comboScience.Items.Add(value);
            }

        }

        private void btncancel1_Click(object sender, EventArgs e)
        {
            new MainForm().Show();
            this.Hide();
        }
    }
  



}
    

