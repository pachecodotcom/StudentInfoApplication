using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentInfoApplication
{
    public partial class frmStudentInfo : Form
    {
        public frmStudentInfo()
        {

            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentInfo student = new StudentInfo(
            studentid.Text,
            firstname.Text,
            lastname.Text

            );

            studentlistbox.Items.Add(student.StudentID);
            firstnamelistbox.Items.Add(student.FirstName);
            lastnamelistbox.Items.Add(student.LastName);
        }

        private void button6_Click(object sender, EventArgs e)
        {

            studentid.Clear();
            firstname.Clear();
            lastname.Clear();
            studentid.Focus();
        }
    }
}
