using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationApplication
{
    public partial class frmStudentRegistration : Form
    {
        public frmStudentRegistration()
        {
            InitializeComponent();
        }

        private void RegisterStudentButton_Click(object sender, EventArgs e)
        {
            string lastName = LastNameTB.Text;
            string firstName = FirstNameTB.Text;
            string middleName = MiddleNameTB.Text;
            string gender = "";
            int day = Convert.ToInt32(DayCB.Text);
            string month = MonthCB.Text;
            int year = Convert.ToInt32(YearCB.Text);
            string program = ProgramCB.Text;

            if (MaleButton.Checked)
            {
                gender = "Male";
            }
            else if (FemaleButton.Checked)
            {
                gender = "Female";
            }
            MessageBox.Show("Student Name: " + firstName + " " + middleName + ". " + lastName + 
                          "\nGender: " + gender + 
                          "\nDate of Birth: " + day + "/" + month + "/" + year +
                          "\nProgram: " + program);
        }

        private void frmStudentRegistration_Load(object sender, EventArgs e)
        {
            string[] month1 = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
            ArrayList program = new ArrayList();
            program.Add("Bachelor of Science in Computer Science");
            program.Add("Bachelor of Science in Information Technology");
            program.Add("Bachelor of Science in Information Systems");
            program.Add("Bachelor of Science in Computer Engineering");
            foreach (string month in month1)
            {
                MonthCB.Items.Add(month);
            }
            foreach (string prog in program)
            {
                ProgramCB.Items.Add(prog);
            }
        }
    }
}
