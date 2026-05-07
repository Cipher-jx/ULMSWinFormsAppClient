using System;
using System.Text;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmReports : Form
    {
        public FrmReports()
        {
            InitializeComponent();
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            // CHECK EMPTY FIELDS
            if (cmbReportType.SelectedIndex == -1 ||
                txtReportStudentId.Text == "")
            {
                MessageBox.Show("Please select a report type and enter a Student ID.");
                return;
            }

            // VALIDATE STUDENT ID
            long studentIdNumber;

            if (!long.TryParse(txtReportStudentId.Text, out studentIdNumber))
            {
                MessageBox.Show("Student ID must contain only numbers.");
                return;
            }

            if (txtReportStudentId.Text.Length < 13)
            {
                MessageBox.Show("Student ID must be 13 digits.");
                return;
            }

            string reportType = cmbReportType.Text;
            string studentId = txtReportStudentId.Text;

            StringBuilder report = new StringBuilder();

            report.AppendLine("===== ULMS REPORT =====");
            report.AppendLine("Report Type: " + reportType);
            report.AppendLine("Student ID: " + studentId);
            report.AppendLine("Generated On: " + DateTime.Now);
            report.AppendLine();

            // =========================
            // MARKS REPORT
            // =========================
            if (reportType == "Marks Report")
            {
                bool found = false;

                foreach (var m in FrmMarksCapture.MarksList)
                {
                    if (m.StudentId == studentId)
                    {
                        report.AppendLine("Student Name: " + m.StudentName);
                        report.AppendLine("Subject 1: " + m.Subject1);
                        report.AppendLine("Subject 2: " + m.Subject2);
                        report.AppendLine("Subject 3: " + m.Subject3);
                        report.AppendLine("Average: " + m.Average);
                        report.AppendLine("Result: " + m.ResultStatus);
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    report.AppendLine("No marks found for this Student ID.");
                }
            }

            // =========================
            // ENROLLMENT REPORT
            // =========================
            else if (reportType == "Enrollment Report")
            {
                bool found = false;

                foreach (var eItem in FrmCourseEnrollment.EnrollmentList)
                {
                    if (eItem.StudentId == studentId)
                    {
                        report.AppendLine("Student Name: " + eItem.StudentName);
                        report.AppendLine("Course: " + eItem.CourseName);
                        report.AppendLine("Semester: " + eItem.Semester);
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    report.AppendLine("No enrollment found for this Student ID.");
                }
            }

            // =========================
            // STUDENT SUMMARY REPORT
            // =========================
            else if (reportType == "Student Summary Report")
            {
                bool marksFound = false;
                bool enrollmentFound = false;

                // MARKS PART
                foreach (var m in FrmMarksCapture.MarksList)
                {
                    if (m.StudentId == studentId)
                    {
                        report.AppendLine("Student Name: " + m.StudentName);
                        report.AppendLine("Average: " + m.Average);
                        report.AppendLine("Result: " + m.ResultStatus);
                        marksFound = true;
                        break;
                    }
                }

                // ENROLLMENT PART
                foreach (var eItem in FrmCourseEnrollment.EnrollmentList)
                {
                    if (eItem.StudentId == studentId)
                    {
                        report.AppendLine("Course: " + eItem.CourseName);
                        report.AppendLine("Semester: " + eItem.Semester);
                        enrollmentFound = true;
                        break;
                    }
                }

                if (!marksFound && !enrollmentFound)
                {
                    report.AppendLine("No student data found for this ID.");
                }
            }

            else
            {
                report.AppendLine("Invalid report type selected.");
            }

            txtReportOutput.Text = report.ToString();
        }

        private void btnClearReport_Click(object sender, EventArgs e)
        {
            cmbReportType.SelectedIndex = -1;
            txtReportStudentId.Clear();
            txtReportOutput.Clear();
            txtReportStudentId.Focus();
        }

        private void btnBackReport_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}