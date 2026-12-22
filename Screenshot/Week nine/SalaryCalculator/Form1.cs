using System;
using System.Linq;
using System.Windows.Forms;

namespace SalaryCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Clear old results first
            lblGrossSalary.Text = "";
            lblTax.Text = "";
            lblNetSalary.Text = "";

            // 1. Validate the name
            string name = txtEmployeeName.Text.Trim();

            if (name == "")
            {
                ShowError("Employee name cannot be empty.");
                return;
            }
            if (name.Any(char.IsDigit))
            {
                ShowError("Employee name cannot contain numbers.");
                return;
            }
            if (name[0] < 'A' || name[0] > 'Z')
            {
                ShowError("Employee name must start with a capital letter (A-Z).");
                return;
            }
            if (name.Length < 3)
            {
                ShowError("Employee name must have at least 3 characters.");
                return;
            }

            // 2. Convert and validate the numbers
            try
            {
                int basicSalary = int.Parse(txtBasicSalary.Text);
                int overtimeHours = int.Parse(txtOvertimeHours.Text);
                int bonus = int.Parse(txtBonus.Text);

                if (!ValidateSalary(basicSalary, overtimeHours, bonus))
                {
                    ShowError("Basic salary must be greater than 0.\n" +
                              "Overtime hours must be 0 to 100.\n" +
                              "Bonus must be 0 to 10,000.");
                    return;
                }

                // 3. Calculate and display
                int overtimePay = CalculateOvertime(overtimeHours);
                int grossSalary = CalculateGrossSalary(basicSalary, overtimePay, bonus);
                double tax = CalculateTax(grossSalary);
                double netSalary = CalculateNetSalary(grossSalary, tax);

                DisplayResult(grossSalary, tax, netSalary);
            }
            catch (FormatException)
            {
                ShowError("Salary, overtime hours and bonus must be whole numbers.");
            }
            catch (OverflowException)
            {
                ShowError("The number entered is too large.");
            }
        }

        private bool ValidateSalary(int basicSalary, int overtimeHours, int bonus)
        {
            return basicSalary > 0
                && overtimeHours >= 0 && overtimeHours <= 100
                && bonus >= 0 && bonus <= 10000;
        }

        private int CalculateOvertime(int overtimeHours)
        {
            return overtimeHours * 15;
        }

        private int CalculateGrossSalary(int basicSalary, int overtimePay, int bonus)
        {
            return checked(basicSalary + overtimePay + bonus);
        }

        private double CalculateTax(int grossSalary)
        {
            return grossSalary * 0.05;
        }

        private double CalculateNetSalary(int grossSalary, double tax)
        {
            return grossSalary - tax;
        }

        private void DisplayResult(int grossSalary, double tax, double netSalary)
        {
            lblGrossSalary.Text = grossSalary.ToString("N0");
            lblTax.Text = tax.ToString("N2");
            lblNetSalary.Text = netSalary.ToString("N2");
        }

        // Extra challenge: ref parameter and default argument.
        // Example: int salary = 5000; AddBonus(ref salary);  // salary is now 5100
        private void AddBonus(ref int salary, int bonus = 100)
        {
            salary = salary + bonus;
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Invalid Input",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
