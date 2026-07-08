namespace DSAFinalProject
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblHeading = new System.Windows.Forms.Label();
            this.btnmainExit = new System.Windows.Forms.Button();
            this.pnlCategories = new System.Windows.Forms.Panel();
            this.btnBorrowed = new System.Windows.Forms.Button();
            this.btnLiterature = new System.Windows.Forms.Button();
            this.btnScience = new System.Windows.Forms.Button();
            this.btnComputerTech = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlScience = new System.Windows.Forms.Panel();
            this.pnlComputerTech = new System.Windows.Forms.Panel();
            this.pnlLiterature = new System.Windows.Forms.Panel();
            this.txtsearchLiterature = new System.Windows.Forms.TextBox();
            this.btnborrow3 = new System.Windows.Forms.Button();
            this.tblLiterature = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnremoveLiterature = new System.Windows.Forms.Button();
            this.btnaddLiterature = new System.Windows.Forms.Button();
            this.btnsearchLiterature = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.btnborrow2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.tblComputerTech = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnremoveComputerTech = new System.Windows.Forms.Button();
            this.btnaddComputerTech = new System.Windows.Forms.Button();
            this.btnsearchComputerTech = new System.Windows.Forms.Button();
            this.txtsearchComputerTech = new System.Windows.Forms.TextBox();
            this.btnremoveScience = new System.Windows.Forms.Button();
            this.btnaddScience = new System.Windows.Forms.Button();
            this.btnsearchScience = new System.Windows.Forms.Button();
            this.txtsearchScience = new System.Windows.Forms.TextBox();
            this.btnBorrow1 = new System.Windows.Forms.Button();
            this.availScience = new System.Windows.Forms.Label();
            this.tblScience = new System.Windows.Forms.DataGridView();
            this.scienceBooks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlHide = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.pnlCategories.SuspendLayout();
            this.pnlScience.SuspendLayout();
            this.pnlComputerTech.SuspendLayout();
            this.pnlLiterature.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tblLiterature)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblComputerTech)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblScience)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Maroon;
            this.panel1.Controls.Add(this.lblHeading);
            this.panel1.Location = new System.Drawing.Point(-6, -7);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1016, 100);
            this.panel1.TabIndex = 0;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.White;
            this.lblHeading.Location = new System.Drawing.Point(23, 32);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(851, 42);
            this.lblHeading.TabIndex = 1;
            this.lblHeading.Text = "Librarian\'s Bookshelf: Book Borrowing Manager";
            // 
            // btnmainExit
            // 
            this.btnmainExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmainExit.Location = new System.Drawing.Point(9, 447);
            this.btnmainExit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnmainExit.Name = "btnmainExit";
            this.btnmainExit.Size = new System.Drawing.Size(237, 32);
            this.btnmainExit.TabIndex = 2;
            this.btnmainExit.Text = "Exit";
            this.btnmainExit.UseVisualStyleBackColor = true;
            this.btnmainExit.Click += new System.EventHandler(this.button1_Click);
            // 
            // pnlCategories
            // 
            this.pnlCategories.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.pnlCategories.Controls.Add(this.btnmainExit);
            this.pnlCategories.Controls.Add(this.btnBorrowed);
            this.pnlCategories.Controls.Add(this.btnLiterature);
            this.pnlCategories.Controls.Add(this.btnScience);
            this.pnlCategories.Controls.Add(this.btnComputerTech);
            this.pnlCategories.Location = new System.Drawing.Point(-6, 158);
            this.pnlCategories.Name = "pnlCategories";
            this.pnlCategories.Size = new System.Drawing.Size(249, 491);
            this.pnlCategories.TabIndex = 1;
            // 
            // btnBorrowed
            // 
            this.btnBorrowed.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrowed.Location = new System.Drawing.Point(4, 133);
            this.btnBorrowed.Name = "btnBorrowed";
            this.btnBorrowed.Size = new System.Drawing.Size(246, 47);
            this.btnBorrowed.TabIndex = 3;
            this.btnBorrowed.Text = "Borrowed Books";
            this.btnBorrowed.UseVisualStyleBackColor = true;
            this.btnBorrowed.Click += new System.EventHandler(this.btnBorrowed_Click);
            // 
            // btnLiterature
            // 
            this.btnLiterature.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLiterature.Location = new System.Drawing.Point(4, 90);
            this.btnLiterature.Name = "btnLiterature";
            this.btnLiterature.Size = new System.Drawing.Size(246, 47);
            this.btnLiterature.TabIndex = 2;
            this.btnLiterature.Text = "Literature";
            this.btnLiterature.UseVisualStyleBackColor = true;
            this.btnLiterature.Click += new System.EventHandler(this.btnLiterature_Click);
            // 
            // btnScience
            // 
            this.btnScience.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnScience.Location = new System.Drawing.Point(4, 1);
            this.btnScience.Name = "btnScience";
            this.btnScience.Size = new System.Drawing.Size(246, 47);
            this.btnScience.TabIndex = 0;
            this.btnScience.Text = "Science";
            this.btnScience.UseVisualStyleBackColor = true;
            this.btnScience.Click += new System.EventHandler(this.btnScience_Click);
            // 
            // btnComputerTech
            // 
            this.btnComputerTech.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnComputerTech.Location = new System.Drawing.Point(4, 45);
            this.btnComputerTech.Name = "btnComputerTech";
            this.btnComputerTech.Size = new System.Drawing.Size(246, 47);
            this.btnComputerTech.TabIndex = 1;
            this.btnComputerTech.Text = "Computer Technology";
            this.btnComputerTech.UseVisualStyleBackColor = true;
            this.btnComputerTech.Click += new System.EventHandler(this.btnComputerTech_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 93);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(243, 62);
            this.label1.TabIndex = 2;
            this.label1.Text = "Categories";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlScience
            // 
            this.pnlScience.Controls.Add(this.pnlComputerTech);
            this.pnlScience.Controls.Add(this.btnremoveScience);
            this.pnlScience.Controls.Add(this.btnaddScience);
            this.pnlScience.Controls.Add(this.btnsearchScience);
            this.pnlScience.Controls.Add(this.txtsearchScience);
            this.pnlScience.Controls.Add(this.btnBorrow1);
            this.pnlScience.Controls.Add(this.availScience);
            this.pnlScience.Controls.Add(this.tblScience);
            this.pnlScience.Location = new System.Drawing.Point(245, 94);
            this.pnlScience.Name = "pnlScience";
            this.pnlScience.Size = new System.Drawing.Size(760, 544);
            this.pnlScience.TabIndex = 3;
            // 
            // pnlComputerTech
            // 
            this.pnlComputerTech.Controls.Add(this.pnlLiterature);
            this.pnlComputerTech.Controls.Add(this.btnborrow2);
            this.pnlComputerTech.Controls.Add(this.label2);
            this.pnlComputerTech.Controls.Add(this.tblComputerTech);
            this.pnlComputerTech.Controls.Add(this.btnremoveComputerTech);
            this.pnlComputerTech.Controls.Add(this.btnaddComputerTech);
            this.pnlComputerTech.Controls.Add(this.btnsearchComputerTech);
            this.pnlComputerTech.Controls.Add(this.txtsearchComputerTech);
            this.pnlComputerTech.Location = new System.Drawing.Point(0, 0);
            this.pnlComputerTech.Name = "pnlComputerTech";
            this.pnlComputerTech.Size = new System.Drawing.Size(760, 544);
            this.pnlComputerTech.TabIndex = 4;
            // 
            // pnlLiterature
            // 
            this.pnlLiterature.Controls.Add(this.txtsearchLiterature);
            this.pnlLiterature.Controls.Add(this.btnborrow3);
            this.pnlLiterature.Controls.Add(this.tblLiterature);
            this.pnlLiterature.Controls.Add(this.btnremoveLiterature);
            this.pnlLiterature.Controls.Add(this.btnaddLiterature);
            this.pnlLiterature.Controls.Add(this.btnsearchLiterature);
            this.pnlLiterature.Controls.Add(this.label3);
            this.pnlLiterature.Location = new System.Drawing.Point(0, 0);
            this.pnlLiterature.Name = "pnlLiterature";
            this.pnlLiterature.Size = new System.Drawing.Size(760, 544);
            this.pnlLiterature.TabIndex = 5;
            // 
            // txtsearchLiterature
            // 
            this.txtsearchLiterature.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsearchLiterature.Location = new System.Drawing.Point(367, 32);
            this.txtsearchLiterature.Multiline = true;
            this.txtsearchLiterature.Name = "txtsearchLiterature";
            this.txtsearchLiterature.Size = new System.Drawing.Size(185, 29);
            this.txtsearchLiterature.TabIndex = 7;
            // 
            // btnborrow3
            // 
            this.btnborrow3.BackColor = System.Drawing.Color.Maroon;
            this.btnborrow3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnborrow3.ForeColor = System.Drawing.Color.White;
            this.btnborrow3.Location = new System.Drawing.Point(556, 490);
            this.btnborrow3.Name = "btnborrow3";
            this.btnborrow3.Size = new System.Drawing.Size(160, 33);
            this.btnborrow3.TabIndex = 2;
            this.btnborrow3.Text = "Borrow";
            this.btnborrow3.UseVisualStyleBackColor = false;
            this.btnborrow3.Click += new System.EventHandler(this.btnborrow3_Click);
            // 
            // tblLiterature
            // 
            this.tblLiterature.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.tblLiterature.AllowUserToAddRows = false;
            this.tblLiterature.AllowUserToDeleteRows = false;
            this.tblLiterature.AllowUserToResizeColumns = false;
            this.tblLiterature.AllowUserToResizeRows = false;
            this.tblLiterature.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.tblLiterature.ColumnHeadersHeight = 38;
            this.tblLiterature.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tblLiterature.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn3});
            this.tblLiterature.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.tblLiterature.Location = new System.Drawing.Point(44, 77);
            this.tblLiterature.Name = "tblLiterature";
            this.tblLiterature.ReadOnly = true;
            this.tblLiterature.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tblLiterature.RowHeadersWidth = 51;
            this.tblLiterature.ShowEditingIcon = false;
            this.tblLiterature.ShowRowErrors = false;
            this.tblLiterature.Size = new System.Drawing.Size(672, 383);
            this.tblLiterature.StandardTab = true;
            this.tblLiterature.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.Frozen = true;
            this.dataGridViewTextBoxColumn3.HeaderText = "Book Title";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 315;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn3.Width = 672;
            // 
            // btnremoveLiterature
            // 
            this.btnremoveLiterature.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnremoveLiterature.Location = new System.Drawing.Point(657, 30);
            this.btnremoveLiterature.Name = "btnremoveLiterature";
            this.btnremoveLiterature.Size = new System.Drawing.Size(59, 33);
            this.btnremoveLiterature.TabIndex = 10;
            this.btnremoveLiterature.Text = "Remove";
            this.btnremoveLiterature.UseVisualStyleBackColor = false;
            this.btnremoveLiterature.Click += new System.EventHandler(this.btnremoveLiterature_Click);
            // 
            // btnaddLiterature
            // 
            this.btnaddLiterature.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnaddLiterature.Location = new System.Drawing.Point(596, 30);
            this.btnaddLiterature.Name = "btnaddLiterature";
            this.btnaddLiterature.Size = new System.Drawing.Size(59, 33);
            this.btnaddLiterature.TabIndex = 9;
            this.btnaddLiterature.Text = "Add";
            this.btnaddLiterature.UseVisualStyleBackColor = false;
            this.btnaddLiterature.Click += new System.EventHandler(this.btnaddLiterature_Click);
            // 
            // btnsearchLiterature
            // 
            this.btnsearchLiterature.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnsearchLiterature.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnsearchLiterature.BackgroundImage")));
            this.btnsearchLiterature.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnsearchLiterature.ForeColor = System.Drawing.SystemColors.Control;
            this.btnsearchLiterature.Location = new System.Drawing.Point(552, 30);
            this.btnsearchLiterature.Name = "btnsearchLiterature";
            this.btnsearchLiterature.Size = new System.Drawing.Size(35, 33);
            this.btnsearchLiterature.TabIndex = 8;
            this.btnsearchLiterature.UseVisualStyleBackColor = false;
            this.btnsearchLiterature.Click += new System.EventHandler(this.btnsearchLiterature_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(41, 31);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(222, 31);
            this.label3.TabIndex = 1;
            this.label3.Text = "Available Books";
            // 
            // btnborrow2
            // 
            this.btnborrow2.BackColor = System.Drawing.Color.Maroon;
            this.btnborrow2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnborrow2.ForeColor = System.Drawing.Color.White;
            this.btnborrow2.Location = new System.Drawing.Point(556, 490);
            this.btnborrow2.Name = "btnborrow2";
            this.btnborrow2.Size = new System.Drawing.Size(160, 33);
            this.btnborrow2.TabIndex = 2;
            this.btnborrow2.Text = "Borrow";
            this.btnborrow2.UseVisualStyleBackColor = false;
            this.btnborrow2.Click += new System.EventHandler(this.btnborrow2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(41, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(222, 31);
            this.label2.TabIndex = 1;
            this.label2.Text = "Available Books";
            // 
            // tblComputerTech
            // 
            this.tblComputerTech.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.tblComputerTech.AllowUserToAddRows = false;
            this.tblComputerTech.AllowUserToDeleteRows = false;
            this.tblComputerTech.AllowUserToResizeColumns = false;
            this.tblComputerTech.AllowUserToResizeRows = false;
            this.tblComputerTech.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.tblComputerTech.ColumnHeadersHeight = 38;
            this.tblComputerTech.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tblComputerTech.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1});
            this.tblComputerTech.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.tblComputerTech.Location = new System.Drawing.Point(44, 77);
            this.tblComputerTech.Name = "tblComputerTech";
            this.tblComputerTech.ReadOnly = true;
            this.tblComputerTech.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tblComputerTech.RowHeadersWidth = 51;
            this.tblComputerTech.ShowEditingIcon = false;
            this.tblComputerTech.ShowRowErrors = false;
            this.tblComputerTech.Size = new System.Drawing.Size(672, 383);
            this.tblComputerTech.StandardTab = true;
            this.tblComputerTech.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.Frozen = true;
            this.dataGridViewTextBoxColumn1.HeaderText = "Book Title";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 250;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn1.Width = 672;
            // 
            // btnremoveComputerTech
            // 
            this.btnremoveComputerTech.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnremoveComputerTech.Location = new System.Drawing.Point(657, 31);
            this.btnremoveComputerTech.Name = "btnremoveComputerTech";
            this.btnremoveComputerTech.Size = new System.Drawing.Size(59, 33);
            this.btnremoveComputerTech.TabIndex = 14;
            this.btnremoveComputerTech.Text = "Remove";
            this.btnremoveComputerTech.UseVisualStyleBackColor = false;
            this.btnremoveComputerTech.Click += new System.EventHandler(this.btnremoveComputerTech_Click);
            // 
            // btnaddComputerTech
            // 
            this.btnaddComputerTech.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnaddComputerTech.Location = new System.Drawing.Point(596, 31);
            this.btnaddComputerTech.Name = "btnaddComputerTech";
            this.btnaddComputerTech.Size = new System.Drawing.Size(59, 33);
            this.btnaddComputerTech.TabIndex = 13;
            this.btnaddComputerTech.Text = "Add";
            this.btnaddComputerTech.UseVisualStyleBackColor = false;
            this.btnaddComputerTech.Click += new System.EventHandler(this.btnaddComputerTech_Click);
            // 
            // btnsearchComputerTech
            // 
            this.btnsearchComputerTech.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnsearchComputerTech.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnsearchComputerTech.BackgroundImage")));
            this.btnsearchComputerTech.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnsearchComputerTech.ForeColor = System.Drawing.SystemColors.Control;
            this.btnsearchComputerTech.Location = new System.Drawing.Point(552, 31);
            this.btnsearchComputerTech.Name = "btnsearchComputerTech";
            this.btnsearchComputerTech.Size = new System.Drawing.Size(35, 33);
            this.btnsearchComputerTech.TabIndex = 12;
            this.btnsearchComputerTech.UseVisualStyleBackColor = false;
            this.btnsearchComputerTech.Click += new System.EventHandler(this.btnsearchComputerTech_Click);
            // 
            // txtsearchComputerTech
            // 
            this.txtsearchComputerTech.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsearchComputerTech.Location = new System.Drawing.Point(367, 33);
            this.txtsearchComputerTech.Multiline = true;
            this.txtsearchComputerTech.Name = "txtsearchComputerTech";
            this.txtsearchComputerTech.Size = new System.Drawing.Size(185, 29);
            this.txtsearchComputerTech.TabIndex = 11;
            // 
            // btnremoveScience
            // 
            this.btnremoveScience.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnremoveScience.Location = new System.Drawing.Point(658, 29);
            this.btnremoveScience.Name = "btnremoveScience";
            this.btnremoveScience.Size = new System.Drawing.Size(59, 33);
            this.btnremoveScience.TabIndex = 18;
            this.btnremoveScience.Text = "Remove";
            this.btnremoveScience.UseVisualStyleBackColor = false;
            this.btnremoveScience.Click += new System.EventHandler(this.btnremoveScience_Click);
            // 
            // btnaddScience
            // 
            this.btnaddScience.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnaddScience.Location = new System.Drawing.Point(597, 29);
            this.btnaddScience.Name = "btnaddScience";
            this.btnaddScience.Size = new System.Drawing.Size(59, 33);
            this.btnaddScience.TabIndex = 17;
            this.btnaddScience.Text = "Add";
            this.btnaddScience.UseVisualStyleBackColor = false;
            this.btnaddScience.Click += new System.EventHandler(this.btnaddScience_Click);
            // 
            // btnsearchScience
            // 
            this.btnsearchScience.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnsearchScience.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnsearchScience.BackgroundImage")));
            this.btnsearchScience.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnsearchScience.ForeColor = System.Drawing.SystemColors.Control;
            this.btnsearchScience.Location = new System.Drawing.Point(553, 29);
            this.btnsearchScience.Name = "btnsearchScience";
            this.btnsearchScience.Size = new System.Drawing.Size(35, 33);
            this.btnsearchScience.TabIndex = 16;
            this.btnsearchScience.UseVisualStyleBackColor = false;
            this.btnsearchScience.Click += new System.EventHandler(this.btnsearchScience_Click);
            // 
            // txtsearchScience
            // 
            this.txtsearchScience.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsearchScience.Location = new System.Drawing.Point(368, 31);
            this.txtsearchScience.Multiline = true;
            this.txtsearchScience.Name = "txtsearchScience";
            this.txtsearchScience.Size = new System.Drawing.Size(185, 29);
            this.txtsearchScience.TabIndex = 15;
            // 
            // btnBorrow1
            // 
            this.btnBorrow1.BackColor = System.Drawing.Color.Maroon;
            this.btnBorrow1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrow1.ForeColor = System.Drawing.Color.White;
            this.btnBorrow1.Location = new System.Drawing.Point(556, 490);
            this.btnBorrow1.Name = "btnBorrow1";
            this.btnBorrow1.Size = new System.Drawing.Size(160, 33);
            this.btnBorrow1.TabIndex = 2;
            this.btnBorrow1.Text = "Borrow";
            this.btnBorrow1.UseVisualStyleBackColor = false;
            this.btnBorrow1.Click += new System.EventHandler(this.btnBorrow1_Click);
            // 
            // availScience
            // 
            this.availScience.AutoSize = true;
            this.availScience.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.availScience.Location = new System.Drawing.Point(41, 31);
            this.availScience.Name = "availScience";
            this.availScience.Size = new System.Drawing.Size(222, 31);
            this.availScience.TabIndex = 1;
            this.availScience.Text = "Available Books";
            // 
            // tblScience
            // 
            this.tblScience.AccessibleRole = System.Windows.Forms.AccessibleRole.ScrollBar;
            this.tblScience.AllowUserToAddRows = false;
            this.tblScience.AllowUserToDeleteRows = false;
            this.tblScience.AllowUserToResizeColumns = false;
            this.tblScience.AllowUserToResizeRows = false;
            this.tblScience.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.tblScience.ColumnHeadersHeight = 38;
            this.tblScience.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tblScience.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.scienceBooks});
            this.tblScience.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.tblScience.Location = new System.Drawing.Point(44, 77);
            this.tblScience.Name = "tblScience";
            this.tblScience.ReadOnly = true;
            this.tblScience.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tblScience.RowHeadersWidth = 51;
            this.tblScience.ShowEditingIcon = false;
            this.tblScience.ShowRowErrors = false;
            this.tblScience.Size = new System.Drawing.Size(672, 383);
            this.tblScience.StandardTab = true;
            this.tblScience.TabIndex = 0;
            // 
            // scienceBooks
            // 
            this.scienceBooks.Frozen = true;
            this.scienceBooks.HeaderText = "Book Title";
            this.scienceBooks.MinimumWidth = 250;
            this.scienceBooks.Name = "scienceBooks";
            this.scienceBooks.ReadOnly = true;
            this.scienceBooks.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.scienceBooks.Width = 672;
            // 
            // pnlHide
            // 
            this.pnlHide.Location = new System.Drawing.Point(242, 96);
            this.pnlHide.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlHide.Name = "pnlHide";
            this.pnlHide.Size = new System.Drawing.Size(754, 540);
            this.pnlHide.TabIndex = 4;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1005, 642);
            this.Controls.Add(this.pnlHide);
            this.Controls.Add(this.pnlScience);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlCategories);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainForm";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlCategories.ResumeLayout(false);
            this.pnlScience.ResumeLayout(false);
            this.pnlScience.PerformLayout();
            this.pnlComputerTech.ResumeLayout(false);
            this.pnlComputerTech.PerformLayout();
            this.pnlLiterature.ResumeLayout(false);
            this.pnlLiterature.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tblLiterature)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblComputerTech)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblScience)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Panel pnlCategories;
        private System.Windows.Forms.Button btnBorrowed;
        private System.Windows.Forms.Button btnLiterature;
        private System.Windows.Forms.Button btnScience;
        private System.Windows.Forms.Button btnComputerTech;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlScience;
        public System.Windows.Forms.DataGridView tblScience;
        private System.Windows.Forms.Button btnBorrow1;
        private System.Windows.Forms.Label availScience;
        private System.Windows.Forms.Panel pnlComputerTech;
        private System.Windows.Forms.Button btnborrow2;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.DataGridView tblComputerTech;
        private System.Windows.Forms.Panel pnlLiterature;
        private System.Windows.Forms.Button btnborrow3;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.DataGridView tblLiterature;
        private System.Windows.Forms.Button btnmainExit;
        private System.Windows.Forms.Button btnaddLiterature;
        private System.Windows.Forms.Button btnsearchLiterature;
        private System.Windows.Forms.TextBox txtsearchLiterature;
        private System.Windows.Forms.Button btnremoveLiterature;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.Button btnremoveComputerTech;
        private System.Windows.Forms.Button btnaddComputerTech;
        private System.Windows.Forms.Button btnsearchComputerTech;
        private System.Windows.Forms.TextBox txtsearchComputerTech;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.Button btnremoveScience;
        private System.Windows.Forms.Button btnaddScience;
        private System.Windows.Forms.Button btnsearchScience;
        private System.Windows.Forms.TextBox txtsearchScience;
        private System.Windows.Forms.DataGridViewTextBoxColumn scienceBooks;
        private System.Windows.Forms.Panel pnlHide;
    }
}