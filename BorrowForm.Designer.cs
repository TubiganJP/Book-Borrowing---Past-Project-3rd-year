namespace DSAFinalProject
{
    partial class BorrowForm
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
            this.pnlborrowForm = new System.Windows.Forms.Panel();
            this.btncancel1 = new System.Windows.Forms.Button();
            this.comboScience = new System.Windows.Forms.ComboBox();
            this.btnBorrowScience = new System.Windows.Forms.Button();
            this.datetimeScience = new System.Windows.Forms.DateTimePicker();
            this.lblDatetime = new System.Windows.Forms.Label();
            this.lblBorrowed = new System.Windows.Forms.Label();
            this.txtstudID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFullname = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblBorrow = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlborrowForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlborrowForm
            // 
            this.pnlborrowForm.BackColor = System.Drawing.SystemColors.Control;
            this.pnlborrowForm.Controls.Add(this.btncancel1);
            this.pnlborrowForm.Controls.Add(this.comboScience);
            this.pnlborrowForm.Controls.Add(this.btnBorrowScience);
            this.pnlborrowForm.Controls.Add(this.datetimeScience);
            this.pnlborrowForm.Controls.Add(this.lblDatetime);
            this.pnlborrowForm.Controls.Add(this.lblBorrowed);
            this.pnlborrowForm.Controls.Add(this.txtstudID);
            this.pnlborrowForm.Controls.Add(this.label1);
            this.pnlborrowForm.Controls.Add(this.txtFullname);
            this.pnlborrowForm.Controls.Add(this.lblName);
            this.pnlborrowForm.Controls.Add(this.lblBorrow);
            this.pnlborrowForm.Location = new System.Drawing.Point(53, 48);
            this.pnlborrowForm.Margin = new System.Windows.Forms.Padding(4);
            this.pnlborrowForm.Name = "pnlborrowForm";
            this.pnlborrowForm.Size = new System.Drawing.Size(553, 598);
            this.pnlborrowForm.TabIndex = 0;
            // 
            // btncancel1
            // 
            this.btncancel1.BackColor = System.Drawing.Color.Maroon;
            this.btncancel1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btncancel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncancel1.ForeColor = System.Drawing.Color.White;
            this.btncancel1.Location = new System.Drawing.Point(299, 534);
            this.btncancel1.Margin = new System.Windows.Forms.Padding(4);
            this.btncancel1.Name = "btncancel1";
            this.btncancel1.Size = new System.Drawing.Size(96, 38);
            this.btncancel1.TabIndex = 12;
            this.btncancel1.Text = "Cancel";
            this.btncancel1.UseVisualStyleBackColor = false;
            this.btncancel1.Click += new System.EventHandler(this.btncancel1_Click);
            // 
            // comboScience
            // 
            this.comboScience.DropDownHeight = 120;
            this.comboScience.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboScience.FormattingEnabled = true;
            this.comboScience.IntegralHeight = false;
            this.comboScience.Location = new System.Drawing.Point(56, 297);
            this.comboScience.Margin = new System.Windows.Forms.Padding(4);
            this.comboScience.Name = "comboScience";
            this.comboScience.Size = new System.Drawing.Size(453, 32);
            this.comboScience.TabIndex = 11;
            // 
            // btnBorrowScience
            // 
            this.btnBorrowScience.BackColor = System.Drawing.Color.Maroon;
            this.btnBorrowScience.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrowScience.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrowScience.ForeColor = System.Drawing.Color.White;
            this.btnBorrowScience.Location = new System.Drawing.Point(415, 534);
            this.btnBorrowScience.Margin = new System.Windows.Forms.Padding(4);
            this.btnBorrowScience.Name = "btnBorrowScience";
            this.btnBorrowScience.Size = new System.Drawing.Size(96, 38);
            this.btnBorrowScience.TabIndex = 10;
            this.btnBorrowScience.Text = "Borrow";
            this.btnBorrowScience.UseVisualStyleBackColor = false;
            this.btnBorrowScience.Click += new System.EventHandler(this.btnBorrowForm_Click);
            // 
            // datetimeScience
            // 
            this.datetimeScience.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datetimeScience.Enabled = false;
            this.datetimeScience.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datetimeScience.Location = new System.Drawing.Point(56, 382);
            this.datetimeScience.Margin = new System.Windows.Forms.Padding(4);
            this.datetimeScience.Name = "datetimeScience";
            this.datetimeScience.Size = new System.Drawing.Size(337, 26);
            this.datetimeScience.TabIndex = 9;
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
            this.txtstudID.Margin = new System.Windows.Forms.Padding(4);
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
            this.txtFullname.Margin = new System.Windows.Forms.Padding(4);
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
            this.panel1.Location = new System.Drawing.Point(53, 119);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(553, 14);
            this.panel1.TabIndex = 11;
            // 
            // BorrowForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Maroon;
            this.ClientSize = new System.Drawing.Size(663, 700);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlborrowForm);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "BorrowForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BorrowForm";
            this.Load += new System.EventHandler(this.BorrowForm_Load);
            this.pnlborrowForm.ResumeLayout(false);
            this.pnlborrowForm.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlborrowForm;
        private System.Windows.Forms.Label lblBorrow;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFullname;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblBorrowed;
        private System.Windows.Forms.TextBox txtstudID;
        private System.Windows.Forms.Button btnBorrowScience;
        private System.Windows.Forms.DateTimePicker datetimeScience;
        private System.Windows.Forms.Label lblDatetime;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox comboScience;
        private System.Windows.Forms.Button btncancel1;
    }
}