using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmStudentRegistration : Form
    {
        public FrmStudentRegistration()
        {
            InitializeComponent();
        }

        private void btnSaveStudent_Click(object sender, EventArgs e)
        {
            // CHECK IF ANY FIELD IS EMPTY
            if (txtStudentId.Text == "" ||
                txtFullName.Text == "" ||
                txtEmail.Text == "" ||
                txtAge.Text == "" ||
                cmbProgramme.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // FULL NAME VALIDATION (must include surname)
            if (!txtFullName.Text.Contains(" "))
            {
                MessageBox.Show("Please enter both name and surname.");
                return;
            }

            // FULL NAME LETTER VALIDATION (ONLY LETTERS + SPACES)
            if (!Regex.IsMatch(txtFullName.Text, @"^[A-Za-z ]+$"))
            {
                MessageBox.Show("Name must contain only letters.");
                return;
            }

            // CAPITAL LETTER CHECK (each word must start with capital)
            string[] nameParts = txtFullName.Text.Split(' ');

            foreach (string part in nameParts)
            {
                if (part.Length > 0)
                {
                    if (!char.IsUpper(part[0]))
                    {
                        MessageBox.Show("Each name and surname must start with a capital letter.");
                        return;
                    }
                }
            }

            // EMAIL VALIDATION (basic check)
            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            // AGE VALIDATION
            int age;
            if (!int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Age must be a number.");
                return;
            }

            if (age < 16 || age > 100)
            {
                MessageBox.Show("Please enter a realistic age.");
                return;
            }

            // STUDENT ID VALIDATION
            long studentIdNumber;

            if (!long.TryParse(txtStudentId.Text, out studentIdNumber))
            {
                MessageBox.Show("Student ID must contain only numbers.");
                return;
            }

            if (txtStudentId.Text.Length < 13)
            {
                MessageBox.Show("Student ID must be 13 digits.");
                return;
            }

            // CREATE STUDENT OBJECT
            Student student = new Student
            {
                StudentId = txtStudentId.Text,
                FullName = txtFullName.Text,
                Email = txtEmail.Text,
                Age = age,
                Programme = cmbProgramme.Text
            };

            // OUTPUT
            txtStudentOutput.Text =
                "Student saved successfully!" + Environment.NewLine +
                "Student ID: " + student.StudentId + Environment.NewLine +
                "Full Name: " + student.FullName + Environment.NewLine +
                "Email: " + student.Email + Environment.NewLine +
                "Age: " + student.Age + Environment.NewLine +
                "Programme: " + student.Programme;
        }

        private void btnClearStudent_Click(object sender, EventArgs e)
        {
            txtStudentId.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtAge.Clear();
            cmbProgramme.SelectedIndex = -1;
            txtStudentOutput.Clear();
            txtStudentId.Focus();
        }

        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}