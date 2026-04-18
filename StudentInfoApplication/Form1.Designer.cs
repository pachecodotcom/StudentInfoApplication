namespace StudentInfoApplication
{
    partial class frmStudentInfo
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.studentid = new System.Windows.Forms.TextBox();
            this.lastname = new System.Windows.Forms.TextBox();
            this.firstname = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.studentlistbox = new System.Windows.Forms.ListBox();
            this.firstnamelistbox = new System.Windows.Forms.ListBox();
            this.lastnamelistbox = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Snap ITC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.label1.Location = new System.Drawing.Point(23, 64);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Student ID*";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Snap ITC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(345, 64);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "Last name*";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Snap ITC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(706, 64);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "First name*";
            // 
            // studentid
            // 
            this.studentid.BackColor = System.Drawing.SystemColors.HotTrack;
            this.studentid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.studentid.Location = new System.Drawing.Point(27, 89);
            this.studentid.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.studentid.Name = "studentid";
            this.studentid.Size = new System.Drawing.Size(303, 22);
            this.studentid.TabIndex = 3;
            // 
            // lastname
            // 
            this.lastname.BackColor = System.Drawing.SystemColors.HotTrack;
            this.lastname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lastname.Location = new System.Drawing.Point(349, 89);
            this.lastname.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.lastname.Name = "lastname";
            this.lastname.Size = new System.Drawing.Size(339, 22);
            this.lastname.TabIndex = 4;
            // 
            // firstname
            // 
            this.firstname.BackColor = System.Drawing.SystemColors.HotTrack;
            this.firstname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.firstname.Location = new System.Drawing.Point(710, 89);
            this.firstname.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.firstname.Name = "firstname";
            this.firstname.Size = new System.Drawing.Size(315, 22);
            this.firstname.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Snap ITC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(23, 146);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(173, 22);
            this.label4.TabIndex = 6;
            this.label4.Text = "Student ID List";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Snap ITC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(345, 146);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(174, 22);
            this.label5.TabIndex = 7;
            this.label5.Text = "First Name List";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Snap ITC", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(706, 146);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(167, 22);
            this.label6.TabIndex = 8;
            this.label6.Text = "Last Name List";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.BackgroundImage = global::StudentInfoApplication.Properties.Resources.red_comic_cartoon_background_design_template_vector;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Snap ITC", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(399, 366);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(235, 46);
            this.button1.TabIndex = 9;
            this.button1.Text = "Submit";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // studentlistbox
            // 
            this.studentlistbox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.studentlistbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.studentlistbox.Font = new System.Drawing.Font("Snap ITC", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentlistbox.FormattingEnabled = true;
            this.studentlistbox.ItemHeight = 15;
            this.studentlistbox.Location = new System.Drawing.Point(27, 171);
            this.studentlistbox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.studentlistbox.Name = "studentlistbox";
            this.studentlistbox.Size = new System.Drawing.Size(303, 167);
            this.studentlistbox.TabIndex = 10;
            // 
            // firstnamelistbox
            // 
            this.firstnamelistbox.BackColor = System.Drawing.Color.Red;
            this.firstnamelistbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.firstnamelistbox.Font = new System.Drawing.Font("Snap ITC", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.firstnamelistbox.FormattingEnabled = true;
            this.firstnamelistbox.ItemHeight = 15;
            this.firstnamelistbox.Location = new System.Drawing.Point(349, 171);
            this.firstnamelistbox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.firstnamelistbox.Name = "firstnamelistbox";
            this.firstnamelistbox.Size = new System.Drawing.Size(339, 167);
            this.firstnamelistbox.TabIndex = 11;
            // 
            // lastnamelistbox
            // 
            this.lastnamelistbox.BackColor = System.Drawing.Color.Cyan;
            this.lastnamelistbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lastnamelistbox.Font = new System.Drawing.Font("Snap ITC", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lastnamelistbox.FormattingEnabled = true;
            this.lastnamelistbox.ItemHeight = 15;
            this.lastnamelistbox.Location = new System.Drawing.Point(710, 171);
            this.lastnamelistbox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.lastnamelistbox.Name = "lastnamelistbox";
            this.lastnamelistbox.Size = new System.Drawing.Size(315, 167);
            this.lastnamelistbox.TabIndex = 12;
            // 
            // frmStudentInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::StudentInfoApplication.Properties.Resources.bright_comic_background_flat_design_free_vector;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1051, 440);
            this.Controls.Add(this.lastnamelistbox);
            this.Controls.Add(this.firstnamelistbox);
            this.Controls.Add(this.studentlistbox);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.firstname);
            this.Controls.Add(this.lastname);
            this.Controls.Add(this.studentid);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Elephant", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frmStudentInfo";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox studentid;
        private System.Windows.Forms.TextBox lastname;
        private System.Windows.Forms.TextBox firstname;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListBox studentlistbox;
        private System.Windows.Forms.ListBox firstnamelistbox;
        private System.Windows.Forms.ListBox lastnamelistbox;
    }
}

