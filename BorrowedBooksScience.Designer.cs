namespace DSAFinalProject
{
    partial class BorrowedBooksScience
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BorrowedBooksScience));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblborrowed = new System.Windows.Forms.Label();
            this.btnBorrowedLiterature = new System.Windows.Forms.Button();
            this.btnBorrowedAll = new System.Windows.Forms.Button();
            this.btnBorrowedScience = new System.Windows.Forms.Button();
            this.btnBorrowedComputerTech = new System.Windows.Forms.Button();
            this.pnlBorrowedScience = new System.Windows.Forms.Panel();
            this.tblBorrowedScience = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.btnOldestScience = new System.Windows.Forms.Button();
            this.pictureBox8 = new System.Windows.Forms.PictureBox();
            this.btnNewestScience = new System.Windows.Forms.Button();
            this.btnsearchBorrowedScience = new System.Windows.Forms.Button();
            this.txtsearchBorrowedScience = new System.Windows.Forms.TextBox();
            this.btnback = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.pnlBorrowedScience.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tblBorrowedScience)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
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
            // pnlBorrowedScience
            // 
            this.pnlBorrowedScience.Controls.Add(this.tblBorrowedScience);
            this.pnlBorrowedScience.Controls.Add(this.pictureBox7);
            this.pnlBorrowedScience.Controls.Add(this.btnOldestScience);
            this.pnlBorrowedScience.Controls.Add(this.pictureBox8);
            this.pnlBorrowedScience.Controls.Add(this.btnNewestScience);
            this.pnlBorrowedScience.Controls.Add(this.btnsearchBorrowedScience);
            this.pnlBorrowedScience.Controls.Add(this.txtsearchBorrowedScience);
            this.pnlBorrowedScience.Location = new System.Drawing.Point(56, 120);
            this.pnlBorrowedScience.Margin = new System.Windows.Forms.Padding(4);
            this.pnlBorrowedScience.Name = "pnlBorrowedScience";
            this.pnlBorrowedScience.Size = new System.Drawing.Size(1235, 587);
            this.pnlBorrowedScience.TabIndex = 14;
            // 
            // tblBorrowedScience
            // 
            this.tblBorrowedScience.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tblBorrowedScience.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11,
            this.dataGridViewTextBoxColumn12});
            this.tblBorrowedScience.Location = new System.Drawing.Point(20, 80);
            this.tblBorrowedScience.Margin = new System.Windows.Forms.Padding(4);
            this.tblBorrowedScience.Name = "tblBorrowedScience";
            this.tblBorrowedScience.RowHeadersWidth = 51;
            this.tblBorrowedScience.Size = new System.Drawing.Size(1191, 491);
            this.tblBorrowedScience.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.HeaderText = "Name";
            this.dataGridViewTextBoxColumn9.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.Width = 213;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.HeaderText = "Student ID ";
            this.dataGridViewTextBoxColumn10.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.Width = 212;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.HeaderText = "Book Title";
            this.dataGridViewTextBoxColumn11.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.Width = 213;
            // 
            // dataGridViewTextBoxColumn12
            // 
            this.dataGridViewTextBoxColumn12.HeaderText = "Time & Date";
            this.dataGridViewTextBoxColumn12.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            this.dataGridViewTextBoxColumn12.Width = 212;
            // 
            // pictureBox7
            // 
            this.pictureBox7.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox7.Image")));
            this.pictureBox7.Location = new System.Drawing.Point(1169, 32);
            this.pictureBox7.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(40, 34);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox7.TabIndex = 4;
            this.pictureBox7.TabStop = false;
            // 
            // btnOldestScience
            // 
            this.btnOldestScience.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnOldestScience.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOldestScience.Location = new System.Drawing.Point(1096, 31);
            this.btnOldestScience.Margin = new System.Windows.Forms.Padding(4);
            this.btnOldestScience.Name = "btnOldestScience";
            this.btnOldestScience.Size = new System.Drawing.Size(75, 37);
            this.btnOldestScience.TabIndex = 3;
            this.btnOldestScience.Text = "Oldest";
            this.btnOldestScience.UseVisualStyleBackColor = false;
            this.btnOldestScience.Click += new System.EventHandler(this.btnOldestScience_Click);
            // 
            // pictureBox8
            // 
            this.pictureBox8.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox8.Image")));
            this.pictureBox8.Location = new System.Drawing.Point(1048, 33);
            this.pictureBox8.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Size = new System.Drawing.Size(40, 34);
            this.pictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox8.TabIndex = 2;
            this.pictureBox8.TabStop = false;
            // 
            // btnNewestScience
            // 
            this.btnNewestScience.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnNewestScience.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewestScience.Location = new System.Drawing.Point(975, 32);
            this.btnNewestScience.Margin = new System.Windows.Forms.Padding(4);
            this.btnNewestScience.Name = "btnNewestScience";
            this.btnNewestScience.Size = new System.Drawing.Size(75, 37);
            this.btnNewestScience.TabIndex = 1;
            this.btnNewestScience.Text = "Newest";
            this.btnNewestScience.UseVisualStyleBackColor = false;
            this.btnNewestScience.Click += new System.EventHandler(this.btnNewestScience_Click);
            // 
            // btnsearchBorrowedScience
            // 
            this.btnsearchBorrowedScience.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnsearchBorrowedScience.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnsearchBorrowedScience.BackgroundImage")));
            this.btnsearchBorrowedScience.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnsearchBorrowedScience.ForeColor = System.Drawing.SystemColors.Control;
            this.btnsearchBorrowedScience.Location = new System.Drawing.Point(917, 32);
            this.btnsearchBorrowedScience.Margin = new System.Windows.Forms.Padding(4);
            this.btnsearchBorrowedScience.Name = "btnsearchBorrowedScience";
            this.btnsearchBorrowedScience.Size = new System.Drawing.Size(47, 37);
            this.btnsearchBorrowedScience.TabIndex = 10;
            this.btnsearchBorrowedScience.UseVisualStyleBackColor = false;
            this.btnsearchBorrowedScience.Click += new System.EventHandler(this.btnsearchBorrowedScience_Click);
            // 
            // txtsearchBorrowedScience
            // 
            this.txtsearchBorrowedScience.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsearchBorrowedScience.Location = new System.Drawing.Point(615, 34);
            this.txtsearchBorrowedScience.Margin = new System.Windows.Forms.Padding(4);
            this.txtsearchBorrowedScience.Multiline = true;
            this.txtsearchBorrowedScience.Name = "txtsearchBorrowedScience";
            this.txtsearchBorrowedScience.Size = new System.Drawing.Size(301, 32);
            this.txtsearchBorrowedScience.TabIndex = 9;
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
            this.btnback.TabIndex = 15;
            this.btnback.Text = "Back";
            this.btnback.UseVisualStyleBackColor = false;
            this.btnback.Click += new System.EventHandler(this.btnback_Click);
            // 
            // BorrowedBooksScience
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1340, 790);
            this.Controls.Add(this.btnback);
            this.Controls.Add(this.pnlBorrowedScience);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "BorrowedBooksScience";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BorrowedBooksScience";
            this.Load += new System.EventHandler(this.BorrowedBooksScience_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlBorrowedScience.ResumeLayout(false);
            this.pnlBorrowedScience.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tblBorrowedScience)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblborrowed;
        private System.Windows.Forms.Button btnBorrowedLiterature;
        private System.Windows.Forms.Button btnBorrowedAll;
        private System.Windows.Forms.Button btnBorrowedScience;
        private System.Windows.Forms.Button btnBorrowedComputerTech;
        private System.Windows.Forms.Panel pnlBorrowedScience;
        private System.Windows.Forms.DataGridView tblBorrowedScience;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.Button btnOldestScience;
        private System.Windows.Forms.PictureBox pictureBox8;
        private System.Windows.Forms.Button btnNewestScience;
        private System.Windows.Forms.Button btnsearchBorrowedScience;
        private System.Windows.Forms.TextBox txtsearchBorrowedScience;
        private System.Windows.Forms.Button btnback;
    }
}