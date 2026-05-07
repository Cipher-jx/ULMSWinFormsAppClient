using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmCourseEnrollment : Form
    {
        public static List<Enrollment> EnrollmentList = new List<Enrollment>();

        public FrmCourseEnrollment()
        {
            InitializeComponent();
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            // EMPTY FIELD CHECK
            if (txtEnrollStudentId.Text == "" ||
                txtEnrollStudentName.Text == "" ||
                cmbCourse.SelectedIndex == -1 ||
                cmbSemester.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            // CLEAN INPUT
            txtEnrollStudentId.Text = txtEnrollStudentId.Text.Trim();
            txtEnrollStudentName.Text = txtEnrollStudentName.Text.Trim();

            // NAME MUST HAVE SURNAME
            if (!txtEnrollStudentName.Text.Contains(" "))
            {
                MessageBox.Show("Please enter both name and surname.");
                return;
            }

            // NAME MUST BE LETTERS ONLY
            foreach (char c in txtEnrollStudentName.Text)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    MessageBox.Show("Name must contain only letters.");
                    return;
                }
            }

            // CAPITAL LETTER CHECK
            string[] nameParts = txtEnrollStudentName.Text.Split(' ');

            foreach (string part in nameParts)
            {
                if (part.Length > 0 && !char.IsUpper(part[0]))
                {
                    MessageBox.Show("Each name and surname must start with a capital letter.");
                    return;
                }
            }

            // ID VALIDATION (NO KEY LOCK, ONLY CHECK HERE)
            long studentIdNumber;

            if (!long.TryParse(txtEnrollStudentId.Text, out studentIdNumber))
            {
                MessageBox.Show("Student ID must contain only numbers.");
                return;
            }

            if (txtEnrollStudentId.Text.Length != 13)
            {
                MessageBox.Show("Student ID must be exactly 13 digits.");
                return;
            }

            // DUPLICATE CHECK
            foreach (var item in EnrollmentList)
            {
                if (item.StudentId == txtEnrollStudentId.Text)
                {
                    MessageBox.Show("This student is already enrolled.");
                    return;
                }
            }

            // CREATE ENROLLMENT
            Enrollment enrollment = new Enrollment
            {
                StudentId = txtEnrollStudentId.Text,
                StudentName = txtEnrollStudentName.Text,
                CourseName = cmbCourse.Text,
                Semester = cmbSemester.Text
            };

            EnrollmentList.Add(enrollment);

            txtEnrollmentOutput.Text =
                "Enrollment completed successfully!" + Environment.NewLine +
                "Student ID: " + enrollment.StudentId + Environment.NewLine +
                "Student Name: " + enrollment.StudentName + Environment.NewLine +
                "Course: " + enrollment.CourseName + Environment.NewLine +
                "Semester: " + enrollment.Semester;
        }

        private void btnClearEnrollment_Click(object sender, EventArgs e)
        {
            txtEnrollStudentId.Clear();
            txtEnrollStudentName.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbSemester.SelectedIndex = -1;
            txtEnrollmentOutput.Clear();
            txtEnrollStudentId.Focus();
        }

        private void btnBackEnrollment_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}