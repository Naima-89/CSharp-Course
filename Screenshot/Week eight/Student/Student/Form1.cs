using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void btnCakculate_Click(object sender, EventArgs e)
        {
            // clear old results so they do not stay if the new input is wrong
            ClearResults();

            try
            {
                // reading three marks variable to store marks
                // create variable to store marks

             double programming, database, networking;
                // coverting String into double using parsemethod
                programming=double.Parse(txtProgramming.Text);
                database= double.Parse(txtDatabase.Text);   
                networking=double.Parse((string)txtNetworking.Text);

                //Reading Student name
                // creating variab to store  student name
                string fullName;
                fullName=txtStudentName.Text.Trim();
                // checking full Name
                if (fullName == "")
                {
                    MessageBox.Show("fadklan soo gali magacaa");
                    return;

                }
               // checking  fullname countain digit
               //Reject the name if contain any digit
                if(fullName.Any(char.IsDigit))
                {
                    MessageBox.Show("fullname is not allowed numbers");
                    return;
                }
                // 
                if (!char.IsUpper(fullName[0])){

                    MessageBox.Show("first letetr is uppercase");
                    return;

                }
                if (fullName.Length < 12)
                {
                    MessageBox.Show("Please enter fullname");
                    return;
                }

                // checking that every mark is between 0 and 100
                if (!IsValidMark(programming) || !IsValidMark(database) || !IsValidMark(networking))
                {
                    MessageBox.Show("Marks must be between 0 and 100");
                    return;
                }

                // calculating the results
                double total = CalculateTotal(programming, database, networking);
                double average = total / 3;

                // showing the results
                LblToatl.Text = total.ToString("0.##");
                lblAverage.Text = average.ToString("0.00");
                lblGarde.Text = GetGrade(average);
                lblStatus.Text = GetStatus(average);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("marks waxaa loo ogalahy double kaliye");
            } 
            // end button
        }

        // removes the old results from the form
        private void ClearResults()
        {
            LblToatl.Text = "";
            lblAverage.Text = "";
            lblGarde.Text = "";
            lblStatus.Text = "";
        }

        // returns true if the mark is between 0 and 100
        private bool IsValidMark(double mark)
        {
            return mark >= 0 && mark <= 100;
        }

        // returns the sum of the three marks
        private double CalculateTotal(double mark1, double mark2, double mark3)
        {
            return mark1 + mark2 + mark3;
        }

        // returns the letter grade for the average
        private string GetGrade(double average)
        {
            if (average >= 90)
            {
                return "A";
            }
            else if (average >= 80)
            {
                return "B";
            }
            else if (average >= 70)
            {
                return "C";
            }
            else if (average >= 60)
            {
                return "D";
            }
            else
            {
                return "F";
            }
        }

        // returns Pass if the average is 60 or more, otherwise Fail
        private string GetStatus(double average)
        {
            if (average >= 60)
            {
                return "Pass";
            }
            else
            {
                return "Fail";
            }
        }
    }
}
