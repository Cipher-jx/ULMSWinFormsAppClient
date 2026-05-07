using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmMarksCapture : Form
    {
        public static List<MarkRecord> MarksList = new List<MarkRecord>();

        public FrmMarksCapture()
        {
            InitializeComponent();
        }

        private void btnCalculateResults_Click(object sender, EventArgs e)
        {
            // EMPTY FIELD CHECK
            if (txtMarkStudentId.Text == "" ||
                txtMarkStudentName.Text == "" ||
                txtSubject1.Text == "" ||
                txtSubject2.Text == "" ||
                txtSubject3.Text == "")
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            // CLEAN INPUT
            txtMarkStudentId.Text = txtMarkStudentId.Text.Trim();
            txtMarkStudentName.Text = txtMarkStudentName.Text.Trim();

            // NAME MUST HAVE SURNAME
            if (!txtMarkStudentName.Text.Contains(" "))
            {
                MessageBox.Show("Please enter both name and surname.");
                return;
            }

            // NAME MUST ONLY CONTAIN LETTERS
            foreach (char c in txtMarkStudentName.Text)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    MessageBox.Show("Name must contain only letters.");
                    return;
                }
            }

            // CAPITAL LETTER CHECK
            string[] nameParts = txtMarkStudentName.Text.Split(' ');

            foreach (string part in nameParts)
            {
                if (part.Length > 0 && !char.IsUpper(part[0]))
                {
                    MessageBox.Show("Each name and surname must start with a capital letter.");
                    return;
                }
            }

            // STUDENT ID VALIDATION
            long studentIdNumber;

            if (!long.TryParse(txtMarkStudentId.Text, out studentIdNumber))
            {
                MessageBox.Show("Student ID must contain only numbers.");
                return;
            }

            if (txtMarkStudentId.Text.Length != 13)
            {
                MessageBox.Show("Student ID must be exactly 13 digits.");
                return;
            }

            // MARK VALIDATION
            double subject1, subject2, subject3;

            if (!double.TryParse(txtSubject1.Text, out subject1) ||
                !double.TryParse(txtSubject2.Text, out subject2) ||
                !double.TryParse(txtSubject3.Text, out subject3))
            {
                MessageBox.Show("Please enter valid numeric marks.");
                return;
            }

            if (subject1 < 0 || subject1 > 100 ||
                subject2 < 0 || subject2 > 100 ||
                subject3 < 0 || subject3 > 100)
            {
                MessageBox.Show("Marks must be between 0 and 100.");
                return;
            }

            // CREATE RECORD
            MarkRecord record = new MarkRecord
            {
                StudentId = txtMarkStudentId.Text,
                StudentName = txtMarkStudentName.Text,
                Subject1 = subject1,
                Subject2 = subject2,
                Subject3 = subject3
            };

            // CORRECT AVERAGE CALCULATION
            record.Average = (subject1 + subject2 + subject3) / 3;

            // RESULT
            record.ResultStatus = record.Average >= 50 ? "PASS" : "FAIL";

            // SAVE
            MarksList.Add(record);

            // OUTPUT
            txtMarksOutput.Text =
                "Marks processed successfully!" + Environment.NewLine +
                "Student ID: " + record.StudentId + Environment.NewLine +
                "Student Name: " + record.StudentName + Environment.NewLine +
                "Subject 1: " + record.Subject1 + Environment.NewLine +
                "Subject 2: " + record.Subject2 + Environment.NewLine +
                "Subject 3: " + record.Subject3 + Environment.NewLine +
                "Average: " + record.Average + Environment.NewLine +
                "Result: " + record.ResultStatus;
        }

        private void btnClearMarks_Click(object sender, EventArgs e)
        {
            txtMarkStudentId.Clear();
            txtMarkStudentName.Clear();
            txtSubject1.Clear();
            txtSubject2.Clear();
            txtSubject3.Clear();
            txtMarksOutput.Clear();
            txtMarkStudentId.Focus();
        }

        private void btnBackMarks_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}