namespace DSAFinalProject
{
    partial class BorrowedBooks
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BorrowedBooks));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblborrowed = new System.Windows.Forms.Label();
            this.btnBorrowedLiterature = new System.Windows.Forms.Button();
            this.btnBorrowedAll = new System.Windows.Forms.Button();
            this.btnBorrowedScience = new System.Windows.Forms.Button();
            this.btnBorrowedComputerTech = new System.Windows.Forms.Button();
            this.pnlAll = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnOldestAll = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnNewestAll = new System.Windows.Forms.Button();
            this.btnsearchBorrowedAll = new System.Windows.Forms.Button();
            this.txtsearchBorrowedAll = new System.Windows.Forms.TextBox();
            this.tblBorrowedAll = new System.Windows.Forms.DataGridView();
            this.columnCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnStudentID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnDateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnback = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.pnlAll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblBorrowedAll)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Maroon;
            this.panel1.Controls.Add(this.lblborrowed);
            this.panel1.Controls.Add(this.btnBorrowedLiterature);
            this.panel1.Controls.Add(this.btnBorrowedAll);
            this.panel1.Controls.Add(this.btnBorrowedScience);
            this.panel1.Controls.Add(this.btnBorrowedComputerTech);
            this.panel1.Location = new System.Drawing.Point(-8, -1);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1355, 113);
            this.panel1.TabIndex = 1;
            // 
            // lblborrowed
            // 
            this.lblborrowed.AutoSize = true;
            this.lblborrowed.BackColor = System.Drawing.Color.Maroon;
            this.lblborrowed.Font = new System.Drawing.Font("Copperplate Gothic Bold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblborrowed.ForeColor = System.Drawing.Color.White;
            this.lblborrowed.Location = new System.Drawing.Point(505, 14);
            this.lblborrowed.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblborrowed.Name = "lblborrowed";
            this.lblborrowed.Size = new System.Drawing.Size(345, 38);
            this.lblborrowed.TabIndex = 2;
            this.lblborrowed.Text = "Borrowed Books";
            // 
            // btnBorrowedLiterature
            // 
            this.btnBorrowedLiterature.BackColor = System.Drawing.Color.DarkGray;
            this.btnBorrowedLiterature.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrowedLiterature.Location = new System.Drawing.Point(992, 66);
            this.btnBorrowedLiterature.Margin = new System.Windows.Forms.Padding(4);
            this.btnBorrowedLiterature.Name = "btnBorrowedLiterature";
            this.btnBorrowedLiterature.Size = new System.Drawing.Size(303, 43);
            this.btnBorrowedLiterature.TabIndex = 3;
            this.btnBorrowedLiterature.Text = "Literature";
            this.btnBorrowedLiterature.UseVisualStyleBackColor = false;
            this.btnBorrowedLiterature.Click += new System.EventHandler(this.btnBorrowedLiterature_Click);
            // 
            // btnBorrowedAll
            // 
            this.btnBorrowedAll.BackColor = System.Drawing.Color.DarkGray;
            this.btnBorrowedAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrowedAll.Location = new System.Drawing.Point(60, 66);
            this.btnBorrowedAll.Margin = new System.Windows.Forms.Padding(4);
            this.btnBorrowedAll.Name = "btnBorrowedAll";
            this.btnBorrowedAll.Size = new System.Drawing.Size(303, 43);
            this.btnBorrowedAll.TabIndex = 0;
            this.btnBorrowedAll.Text = "All";
            this.btnBorrowedAll.UseVisualStyleBackColor = false;
            this.btnBorrowedAll.Click += new System.EventHandler(this.btnBorrowedAll_Click);
            // 
            // btnBorrowedScience
            // 
            this.btnBorrowedScience.BackColor = System.Drawing.Color.DarkGray;
            this.btnBorrowedScience.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrowedScience.Location = new System.Drawing.Point(371, 66);
            this.btnBorrowedScience.Margin = new System.Windows.Forms.Padding(4);
            this.btnBorrowedScience.Name = "btnBorrowedScience";
            this.btnBorrowedScience.Size = new System.Drawing.Size(303, 43);
            this.btnBorrowedScience.TabIndex = 1;
            this.btnBorrowedScience.Text = "Science";
            this.btnBorrowedScience.UseVisualStyleBackColor = false;
            this.btnBorrowedScience.Click += new System.EventHandler(this.btnBorrowedScience_Click);
            // 
            // btnBorrowedComputerTech
            // 
            this.btnBorrowedComputerTech.BackColor = System.Drawing.Color.DarkGray;
            this.btnBorrowedComputerTech.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrowedComputerTech.Location = new System.Drawing.Point(681, 66);
            this.btnBorrowedComputerTech.Margin = new System.Windows.Forms.Padding(4);
            this.btnBorrowedComputerTech.Name = "btnBorrowedComputerTech";
            this.btnBorrowedComputerTech.Size = new System.Drawing.Size(303, 43);
            this.btnBorrowedComputerTech.TabIndex = 2;
            this.btnBorrowedComputerTech.Text = "CompTech";
            this.btnBorrowedComputerTech.UseVisualStyleBackColor = false;
            this.btnBorrowedComputerTech.Click += new System.EventHandler(this.btnBorrowedComputerTech_Click);
            // 
            // pnlAll
            // 
            this.pnlAll.Controls.Add(this.pictureBox2);
            this.pnlAll.Controls.Add(this.btnOldestAll);
            this.pnlAll.Controls.Add(this.pictureBox1);
            this.pnlAll.Controls.Add(this.btnNewestAll);
            this.pnlAll.Controls.Add(this.btnsearchBorrowedAll);
            this.pnlAll.Controls.Add(this.txtsearchBorrowedAll);
            this.pnlAll.Controls.Add(this.tblBorrowedAll);
            this.pnlAll.Location = new System.Drawing.Point(56, 120);
            this.pnlAll.Margin = new System.Windows.Forms.Padding(4);
            this.pnlAll.Name = "pnlAll";
            this.pnlAll.Size = new System.Drawing.Size(1235, 587);
            this.pnlAll.TabIndex = 2;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(1169, 32);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(40, 34);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 4;
            this.pictureBox2.TabStop = false;
            // 
            // btnOldestAll
            // 
            this.btnOldestAll.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnOldestAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOldestAll.Location = new System.Drawing.Point(1096, 31);
            this.btnOldestAll.Margin = new System.Windows.Forms.Padding(4);
            this.btnOldestAll.Name = "btnOldestAll";
            this.btnOldestAll.Size = new System.Drawing.Size(75, 37);
            this.btnOldestAll.TabIndex = 3;
            this.btnOldestAll.Text = "Oldest";
            this.btnOldestAll.UseVisualStyleBackColor = false;
            this.btnOldestAll.Click += new System.EventHandler(this.btnOldestAll_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1048, 33);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(40, 34);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // btnNewestAll
            // 
            this.btnNewestAll.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnNewestAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewestAll.Location = new System.Drawing.Point(975, 32);
            this.btnNewestAll.Margin = new System.Windows.Forms.Padding(4);
            this.btnNewestAll.Name = "btnNewestAll";
            this.btnNewestAll.Size = new System.Drawing.Size(75, 37);
            this.btnNewestAll.TabIndex = 1;
            this.btnNewestAll.Text = "Newest";
            this.btnNewestAll.UseVisualStyleBackColor = false;
            this.btnNewestAll.Click += new System.EventHandler(this.btnNewestAll_Click);
            // 
            // btnsearchBorrowedAll
            // 
            this.btnsearchBorrowedAll.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnsearchBorrowedAll.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnsearchBorrowedAll.BackgroundImage")));
            this.btnsearchBorrowedAll.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnsearchBorrowedAll.ForeColor = System.Drawing.SystemColors.Control;
            this.btnsearchBorrowedAll.Location = new System.Drawing.Point(917, 32);
            this.btnsearchBorrowedAll.Margin = new System.Windows.Forms.Padding(4);
            this.btnsearchBorrowedAll.Name = "btnsearchBorrowedAll";
            this.btnsearchBorrowedAll.Size = new System.Drawing.Size(47, 37);
            this.btnsearchBorrowedAll.TabIndex = 10;
            this.btnsearchBorrowedAll.UseVisualStyleBackColor = false;
            this.btnsearchBorrowedAll.Click += new System.EventHandler(this.btnsearchBorrowedAll_Click);
            // 
            // txtsearchBorrowedAll
            // 
            this.txtsearchBorrowedAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsearchBorrowedAll.Location = new System.Drawing.Point(615, 34);
            this.txtsearchBorrowedAll.Margin = new System.Windows.Forms.Padding(4);
            this.txtsearchBorrowedAll.Multiline = true;
            this.txtsearchBorrowedAll.Name = "txtsearchBorrowedAll";
            this.txtsearchBorrowedAll.Size = new System.Drawing.Size(301, 32);
            this.txtsearchBorrowedAll.TabIndex = 9;
            // 
            // tblBorrowedAll
            // 
            this.tblBorrowedAll.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tblBorrowedAll.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.columnCategory,
            this.columnName,
            this.columnStudentID,
            this.columnTitle,
            this.columnDateTime});
            this.tblBorrowedAll.Location = new System.Drawing.Point(20, 80);
            this.tblBorrowedAll.Margin = new System.Windows.Forms.Padding(4);
            this.tblBorrowedAll.Name = "tblBorrowedAll";
            this.tblBorrowedAll.RowHeadersWidth = 51;
            this.tblBorrowedAll.Size = new System.Drawing.Size(1191, 491);
            this.tblBorrowedAll.TabIndex = 0;
            // 
            // columnCategory
            // 
            this.columnCategory.HeaderText = "Category";
            this.columnCategory.MinimumWidth = 6;
            this.columnCategory.Name = "columnCategory";
            this.columnCategory.Width = 170;
            // 
            // columnName
            // 
            this.columnName.HeaderText = "Name";
            this.columnName.MinimumWidth = 6;
            this.columnName.Name = "columnName";
            this.columnName.Width = 170;
            // 
            // columnStudentID
            // 
            this.columnStudentID.HeaderText = "Student ID ";
            this.columnStudentID.MinimumWidth = 6;
            this.columnStudentID.Name = "columnStudentID";
            this.columnStudentID.Width = 170;
            // 
            // columnTitle
            // 
            this.columnTitle.HeaderText = "Book Title";
            this.columnTitle.MinimumWidth = 6;
            this.columnTitle.Name = "columnTitle";
            this.columnTitle.Width = 170;
            // 
            // columnDateTime
            // 
            this.columnDateTime.HeaderText = "Time & Date";
            this.columnDateTime.MinimumWidth = 6;
            this.columnDateTime.Name = "columnDateTime";
            this.columnDateTime.Width = 170;
            // 
            // btnback
            // 
            this.btnback.BackColor = System.Drawing.Color.Maroon;
            this.btnback.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnback.ForeColor = System.Drawing.Color.White;
            this.btnback.Location = new System.Drawing.Point(1049, 735);
            this.btnback.Margin = new System.Windows.Forms.Padding(4);
            this.btnback.Name = "btnback";
            this.btnback.Size = new System.Drawing.Size(213, 41);
            this.btnback.TabIndex = 12;
            this.btnback.Text = "Back";
            this.btnback.UseVisualStyleBackColor = false;
            this.btnback.Click += new System.EventHandler(this.btnback_Click);
            // 
            // BorrowedBooks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1340, 790);
            this.Controls.Add(this.btnback);
            this.Controls.Add(this.pnlAll);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "BorrowedBooks";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BorrowedBooks";
            this.Load += new System.EventHandler(this.BorrowedBooks_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlAll.ResumeLayout(false);
            this.pnlAll.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblBorrowedAll)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnBorrowedAll;
        private System.Windows.Forms.Button btnBorrowedScience;
        private System.Windows.Forms.Button btnBorrowedComputerTech;
        private System.Windows.Forms.Button btnBorrowedLiterature;
        private System.Windows.Forms.Label lblborrowed;
        private System.Windows.Forms.Panel pnlAll;
        private System.Windows.Forms.DataGridView tblBorrowedAll;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button btnOldestAll;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnNewestAll;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnName;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnStudentID;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnDateTime;
        private System.Windows.Forms.TextBox txtsearchBorrowedAll;
        private System.Windows.Forms.Button btnsearchBorrowedAll;
        private System.Windows.Forms.Button btnback;
    }
}