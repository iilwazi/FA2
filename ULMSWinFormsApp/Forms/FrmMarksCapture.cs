
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmMarksCapture : Form
    {
        public FrmMarksCapture()
        {
            InitializeComponent();
        }

        private void btnCalculateResults_Click(object sender, EventArgs e)
        {
            MarkRecord record = new MarkRecord();

            record.StudentId = txtMarkStudentId.Text.Trim();
            record.StudentName = txtMarkStudentName.Text.Trim();

            if (string.IsNullOrWhiteSpace(record.StudentId))
            {
                MessageBox.Show("Please enter Student ID.");
                txtMarkStudentId.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(record.StudentName))
            {
                MessageBox.Show("Please enter Student Name.");
                txtMarkStudentName.Focus();
                return;
            }

            // Numeric validation (prevents crash)
            if (!double.TryParse(txtSubject1.Text.Trim(), out double s1) ||
                !double.TryParse(txtSubject2.Text.Trim(), out double s2) ||
                !double.TryParse(txtSubject3.Text.Trim(), out double s3))
            {
                MessageBox.Show("Please enter numeric marks for all three subjects.");
                return;
            }

            //  No negative marks
            if (s1 < 0 || s2 < 0 || s3 < 0)
            {
                MessageBox.Show("Marks cannot be negative.");
                return;
            }

            // change 100 if your max is different
            if (s1 > 100 || s2 > 100 || s3 > 100)
            {
                MessageBox.Show("Marks cannot be more than 100.");
                return;
            }

            record.Subject1 = s1;
            record.Subject2 = s2;
            record.Subject3 = s3;

            //  Correct average
            record.Average = (record.Subject1 + record.Subject2 + record.Subject3) / 3.0;

            // PASS/FAIL
            record.ResultStatus = record.Average >= 50 ? "PASS" : "FAIL";

            txtMarksOutput.Text =
                "Marks processed successfully!" + Environment.NewLine +
                "Student ID: " + record.StudentId + Environment.NewLine +
                "Student Name: " + record.StudentName + Environment.NewLine +
                "Subject 1: " + record.Subject1.ToString("0.##") + Environment.NewLine +
                "Subject 2: " + record.Subject2.ToString("0.##") + Environment.NewLine +
                "Subject 3: " + record.Subject3.ToString("0.##") + Environment.NewLine +
                "Average: " + record.Average.ToString("0.00") + Environment.NewLine +
                "Final Result: " + record.ResultStatus;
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
