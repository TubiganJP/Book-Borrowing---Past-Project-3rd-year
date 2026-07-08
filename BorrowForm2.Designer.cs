namespace DSAFinalProject
{
    partial class BorrowForm2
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
            this.lblBorrow = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlborrowForm = new System.Windows.Forms.Panel();
            this.btncancel2 = new System.Windows.Forms.Button();
            this.comboComputer = new System.Windows.Forms.ComboBox();
            this.btnBorrowComputer = new System.Windows.Forms.Button();
            this.datetimeComputer = new System.Windows.Forms.DateTimePicker();
            this.lblDatetime = new System.Windows.Forms.Label();
            this.lblBorrowed = new System.Windows.Forms.Label();
            this.txtstudID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFullname = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.pnlborrowForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBorrow
            // 
            this.lblBorrow.AutoSize = true;
            this.lblBorrow.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorrow.ForeColor = System.Drawing.Color.Maroon;
            this.lblBorrow.Location = new System.Drawing.Point(47, 18);
            this.lblBorrow.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBorrow.Name = "lblBorrow";
            this.lblBorrow.Size = new System.Drawing.Size(428, 46);
            this.lblBorrow.TabIndex = 0;
            this.lblBorrow.Text = "Book Borrowing Form";
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(55, 122);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(553, 14);
            this.panel1.TabIndex = 13;
            // 
            // pnlborrowForm
            // 
            this.pnlborrowForm.BackColor = System.Drawing.SystemColors.Control;
            this.pnlborrowForm.Controls.Add(this.btncancel2);
            this.pnlborrowForm.Controls.Add(this.comboComputer);
            this.pnlborrowForm.Controls.Add(this.btnBorrowComputer);
            this.pnlborrowForm.Controls.Add(this.datetimeComputer);
            this.pnlborrowForm.Controls.Add(this.lblDatetime);
            this.pnlborrowForm.Controls.Add(this.lblBorrowed);
            this.pnlborrowForm.Controls.Add(this.txtstudID);
            this.pnlborrowForm.Controls.Add(this.label1);
            this.pnlborrowForm.Controls.Add(this.txtFullname);
            this.pnlborrowForm.Controls.Add(this.lblName);
            this.pnlborrowForm.Controls.Add(this.lblBorrow);
            this.pnlborrowForm.Location = new System.Drawing.Point(55, 50);
            this.pnlborrowForm.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlborrowForm.Name = "pnlborrowForm";
            this.pnlborrowForm.Size = new System.Drawing.Size(553, 598);
            this.pnlborrowForm.TabIndex = 12;
            // 
            // btncancel2
            // 
            this.btncancel2.BackColor = System.Drawing.Color.Maroon;
            this.btncancel2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btncancel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncancel2.ForeColor = System.Drawing.Color.White;
            this.btncancel2.Location = new System.Drawing.Point(299, 534);
            this.btncancel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btncancel2.Name = "btncancel2";
            this.btncancel2.Size = new System.Drawing.Size(96, 38);
            this.btncancel2.TabIndex = 13;
            this.btncancel2.Text = "Cancel";
            this.btncancel2.UseVisualStyleBackColor = false;
            this.btncancel2.Click += new System.EventHandler(this.btncancel2_Click);
            // 
            // comboComputer
            // 
            this.comboComputer.DropDownHeight = 120;
            this.comboComputer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboComputer.FormattingEnabled = true;
            this.comboComputer.IntegralHeight = false;
            this.comboComputer.Location = new System.Drawing.Point(56, 297);
            this.comboComputer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboComputer.Name = "comboComputer";
            this.comboComputer.Size = new System.Drawing.Size(453, 32);
            this.comboComputer.TabIndex = 11;
            // 
            // btnBorrowComputer
            // 
            this.btnBorrowComputer.BackColor = System.Drawing.Color.Maroon;
            this.btnBorrowComputer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrowComputer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrowComputer.ForeColor = System.Drawing.Color.White;
            this.btnBorrowComputer.Location = new System.Drawing.Point(411, 534);
            this.btnBorrowComputer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBorrowComputer.Name = "btnBorrowComputer";
            this.btnBorrowComputer.Size = new System.Drawing.Size(96, 38);
            this.btnBorrowComputer.TabIndex = 10;
            this.btnBorrowComputer.Text = "Borrow";
            this.btnBorrowComputer.UseVisualStyleBackColor = false;
            this.btnBorrowComputer.Click += new System.EventHandler(this.btnBorrowComputer_Click);
            // 
            // datetimeComputer
            // 
            this.datetimeComputer.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datetimeComputer.Enabled = false;
            this.datetimeComputer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datetimeComputer.Location = new System.Drawing.Point(56, 382);
            this.datetimeComputer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.datetimeComputer.Name = "datetimeComputer";
            this.datetimeComputer.Size = new System.Drawing.Size(337, 26);
            this.datetimeComputer.TabIndex = 9;
            // 
            // lblDatetime
            // 
            this.lblDatetime.AutoSize = true;
            this.lblDatetime.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDatetime.Location = new System.Drawing.Point(52, 354);
            this.lblDatetime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDatetime.Name = "lblDatetime";
            this.lblDatetime.Size = new System.Drawing.Size(133, 24);
            this.lblDatetime.TabIndex = 8;
            this.lblDatetime.Text = "Date and Time";
            // 
            // lblBorrowed
            // 
            this.lblBorrowed.AutoSize = true;
            this.lblBorrowed.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorrowed.Location = new System.Drawing.Point(52, 270);
            this.lblBorrowed.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBorrowed.Name = "lblBorrowed";
            this.lblBorrowed.Size = new System.Drawing.Size(93, 24);
            this.lblBorrowed.TabIndex = 6;
            this.lblBorrowed.Text = "Book Title";
            // 
            // txtstudID
            // 
            this.txtstudID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtstudID.Location = new System.Drawing.Point(56, 212);
            this.txtstudID.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtstudID.Multiline = true;
            this.txtstudID.Name = "txtstudID";
            this.txtstudID.Size = new System.Drawing.Size(453, 36);
            this.txtstudID.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(52, 186);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 24);
            this.label1.TabIndex = 4;
            this.label1.Text = "Student ID No.";
            // 
            // txtFullname
            // 
            this.txtFullname.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFullname.Location = new System.Drawing.Point(56, 132);
            this.txtFullname.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtFullname.Multiline = true;
            this.txtFullname.Name = "txtFullname";
            this.txtFullname.Size = new System.Drawing.Size(453, 36);
            this.txtFullname.TabIndex = 3;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(52, 106);
            this.lblName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(97, 24);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Full Name";
            // 
            // BorrowForm2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Maroon;
            this.ClientSize = new System.Drawing.Size(663, 700);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlborrowForm);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "BorrowForm2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BorrowForm2";
            this.Load += new System.EventHandler(this.BorrowForm2_Load);
            this.pnlborrowForm.ResumeLayout(false);
            this.pnlborrowForm.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblBorrow;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlborrowForm;
        private System.Windows.Forms.ComboBox comboComputer;
        private System.Windows.Forms.Button btnBorrowComputer;
        private System.Windows.Forms.DateTimePicker datetimeComputer;
        private System.Windows.Forms.Label lblDatetime;
        private System.Windows.Forms.Label lblBorrowed;
        private System.Windows.Forms.TextBox txtstudID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFullname;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Button btncancel2;
    }
}