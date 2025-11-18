using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Lab_Assignment_5
{
    public partial class Form1 : Form
    {
        private List<Employee> employees = new List<Employee>();
        private int nextEmployeeID = 0;

        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(GlobalState.SelectedEmployeeFilePath) &&
                    File.Exists(GlobalState.SelectedEmployeeFilePath))
                {
                    employees = Employee.LoadAllFromFile(GlobalState.SelectedEmployeeFilePath);
                    RefreshEmployeeLists();
                    ErrorDisplayLabel.Text = "Loaded employees from file.";
                }
            }
            catch (Exception ex)
            {
                ErrorDisplayLabel.Text = "Error loading file: " + ex.Message;
            }
        }

        private void SaveEmployeesToSelectedFile()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(GlobalState.SelectedEmployeeFilePath))
                {
                    Employee.SaveAllToFile(GlobalState.SelectedEmployeeFilePath, employees);
                    ErrorDisplayLabel.Text = "Saved employees.";
                }
            }
            catch (Exception ex)
            {
                ErrorDisplayLabel.Text = "Error saving: " + ex.Message;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveEmployeesToSelectedFile();
        }


        private void AddEmployeeButton_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                ErrorDisplayLabel.Text = "Error: First name is required.";
                ErrorDisplayLabel.ForeColor = Color.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                ErrorDisplayLabel.Text = "Error: Last name is required.";
                ErrorDisplayLabel.ForeColor = Color.Red;
                return;
            }

            if (string.IsNullOrWhiteSpace(SSNTextBox.Text))
            {
                ErrorDisplayLabel.Text = "Error: SSN is required.";
                ErrorDisplayLabel.ForeColor = Color.Red;
                return;
            }


            if (!SalaryRadioButton.Checked && !HourlyRadioButton.Checked && !CommissionRadioButton.Checked)
            {
                ErrorDisplayLabel.Text = "Error: Please select an employee type (Salary, Hourly, or Commission).";
                ErrorDisplayLabel.ForeColor = Color.Red;
                return;
            }


            Employee emp = new Employee();
            emp.EmployeeID = nextEmployeeID.ToString("D4");
            emp.FirstName = FirstNameTextBox.Text.Trim();
            emp.LastName = LastNameTextBox.Text.Trim();
            emp.SSN = SSNTextBox.Text.Trim();


            if (SalaryRadioButton.Checked)
            {
                if (!double.TryParse(SalaryPerYearTextBox.Text, out double salary) || salary <= 0)
                {
                    ErrorDisplayLabel.Text = "Error: Please enter a valid yearly salary.";
                    ErrorDisplayLabel.ForeColor = Color.Red;
                    return;
                }

                emp.Type = EmployeeType.Salary;
                emp.SalaryPerYear = salary;
            }
            else if (HourlyRadioButton.Checked)
            {
                if (!double.TryParse(HourlyPayRateTextBox.Text, out double rate) || rate <= 0)
                {
                    ErrorDisplayLabel.Text = "Error: Please enter a valid hourly rate.";
                    ErrorDisplayLabel.ForeColor = Color.Red;
                    return;
                }

                if (!double.TryParse(HourlyOverTimePayRateTextBox.Text, out double overtime) || overtime < 0)
                {
                    ErrorDisplayLabel.Text = "Error: Please enter a valid overtime rate.";
                    ErrorDisplayLabel.ForeColor = Color.Red;
                    return;
                }

                emp.Type = EmployeeType.Hourly;
                emp.HourlyRate = rate;
                emp.OvertimeRate = overtime;
            }
            else if (CommissionRadioButton.Checked)
            {
                if (!double.TryParse(CommissionRateTextBox.Text, out double cRate) || cRate <= 0)
                {
                    ErrorDisplayLabel.Text = "Error: Please enter a valid commission rate.";
                    ErrorDisplayLabel.ForeColor = Color.Red;
                    return;
                }

                emp.Type = EmployeeType.Commission;
                emp.CommissionRate = cRate;
            }


            employees.Add(emp);
            nextEmployeeID++;

            RefreshEmployeeLists();
            SaveEmployeesToSelectedFile();

            ErrorDisplayLabel.Text = $"Employee {emp.FirstName} {emp.LastName} added successfully.";
            ErrorDisplayLabel.ForeColor = Color.Green;
        }

        private void AddSaleToEmployeeButton_Click(object sender, EventArgs e)
        {
            string id = InputEmployeeIDNumberTextBox2.Text;
            Employee emp = employees.Find(x => x.EmployeeID == id);

            if (emp != null && emp.Type == EmployeeType.Commission)
            {
                emp.AddSale(100);
                AllCurrentSalesListBox.Items.Add($"Employee {id}: Sale $100");

                SaveEmployeesToSelectedFile();
            }
        }

        private void ViewEmployeeInformationButton_Click(object sender, EventArgs e)
        {
            string id = InputEmployeeIDNumberTextBox.Text;
            Employee emp = employees.Find(x => x.EmployeeID == id);

            if (emp != null)
            {
                AdvanceEmployeeViewListBox.Items.Clear();
                AdvanceEmployeeViewListBox.Items.Add($"Name: {emp.FirstName} {emp.LastName}");
                AdvanceEmployeeViewListBox.Items.Add($"ID: {emp.EmployeeID}");
                AdvanceEmployeeViewListBox.Items.Add($"SSN: {emp.SSN}");
                AdvanceEmployeeViewListBox.Items.Add($"Weekly Pay: ${emp.CalculateWeeklyPay():F2}");
            }
        }

        private void RefreshEmployeeLists()
        {
            SalaryEmployeesListBox.Items.Clear();
            HourlyEmployeesListBox.Items.Clear();
            CommissionEmployeesListBox.Items.Clear();
            AllCurrentEmployeeListBox.Items.Clear();
            AdvanceEmployeeViewListBox.Items.Clear();

            foreach (var emp in employees)
            {
                string name = $"{emp.FirstName} {emp.LastName} (ID: {emp.EmployeeID})";

                AllCurrentEmployeeListBox.Items.Add(name);

                if (emp.Type == EmployeeType.Salary)
                    SalaryEmployeesListBox.Items.Add(name);

                else if (emp.Type == EmployeeType.Hourly)
                    HourlyEmployeesListBox.Items.Add(name);

                else if (emp.Type == EmployeeType.Commission)
                    CommissionEmployeesListBox.Items.Add(name);

                AdvanceEmployeeViewListBox.Items.Add(name);
            }

            TotalNumberOfEmployeeNumberLabel.Text = employees.Count.ToString();
        }


        private void MainMenuFormButton_Click(object sender, EventArgs e)
        {
            MainMenuForm main = new MainMenuForm();
            main.Show();
            this.Close();
        }

        private void SelectEmployeeFileButton_Click(object sender, EventArgs e)
        {
            SelectEmployeeFileForm form = new SelectEmployeeFileForm();
            form.Show();
            this.Hide();
        }


        private void SalaryEmployeesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void AllSalaryEmployeesLabelLabel_Click(object sender, EventArgs e) 
        {

        }
        private void AllHourlyEmployeesLabel_Click(object sender, EventArgs e)
        {

        }
        private void HourlyEmployeesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void AllCommissionEmployeesLabel_Click(object sender, EventArgs e) 
        {

        }
        private void CommissionEmployeesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void TotalNumberOfEmplyeesLabel_Click(object sender, EventArgs e)
        {

        }
        private void TotalNumberOfEmployeeNumberLabel_Click(object sender, EventArgs e)
        {

        }
        private void AddNewEmployeeLabel_Click(object sender, EventArgs e)
        {

        }
        private void FirstNameTextBox_TextChanged(object sender, EventArgs e)
        {

        }
        private void FirstNameLabel_Click(object sender, EventArgs e)
        {

        }
        private void LastNameLabel_Click(object sender, EventArgs e)
        {

        }
        private void LastNameTextBox_TextChanged(object sender, EventArgs e) 
        {

        }
        private void SSNNumberLabel_Click(object sender, EventArgs e)
        {

        }
        private void SSNTextBox_TextChanged(object sender, EventArgs e)
        {

        }
        private void SalaryRadioButton_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void HourlyRadioButton_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void CommissionRadioButton_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void AllCurrentEmployeesLabel_Click(object sender, EventArgs e)
        {

        }
        private void AllCurrentEmployeeListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void SalaryPerYearLabel_Click(object sender, EventArgs e)
        {

        }
        private void SalaryPerYearTextBox_TextChanged(object sender, EventArgs e)
        {

        }
        private void HourlyPayRateLabel_Click(object sender, EventArgs e)
        {

        }
        private void HourlyPayRateTextBox_TextChanged(object sender, EventArgs e) 
        {

        }
        private void HourlyOverTimePayRateTextBox_TextChanged(object sender, EventArgs e)
        {

        }
        private void HourlyOverTimePayRateLabel_Click(object sender, EventArgs e) 
        {

        }
        private void CommissionRateLabel_Click(object sender, EventArgs e)
        {

        }
        private void CommissionRateTextBox_TextChanged(object sender, EventArgs e)
        {

        }
        private void EmployeeIDALabel_Click(object sender, EventArgs e) 
        {

        }
        private void EmployeeIDNumberALabel_Click(object sender, EventArgs e) 
        {

        }
        private void EmployeeIDNumberBLabel_Click(object sender, EventArgs e) 
        {

        }
        private void EmployeeIDBLabel_Click(object sender, EventArgs e)
        {

        }
        private void EmployeeIDNumberCLabel_Click(object sender, EventArgs e) 
        {

        }
        private void EmployeeIDCLabel_Click(object sender, EventArgs e) 
        {

        }
        private void AdvanceEmployeeViewLabel_Click(object sender, EventArgs e)
        {

        }
        private void AdvanceEmployeeViewListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void InputEmployeeIDNumberLabel_Click(object sender, EventArgs e)
        {

        }
        private void InputEmployeeIDNumberTextBox_TextChanged(object sender, EventArgs e) 
        {

        }
        private void InputEmployeeIDNumberTextBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void InputEmployeeIDNumberLabel2_Click(object sender, EventArgs e)
        {

        }
        private void AllCurrentSalesListBox_SelectedIndexChanged(object sender, EventArgs e) 
        {

        }
        private void AllCurrentSalesLabel_Click(object sender, EventArgs e)
        {

        }
        private void ErrorDisplayLabel_Click(object sender, EventArgs e) 
        {

        }
        private void ExitQuitButton_Click_1(object sender, EventArgs e) 
        {
            
        }
    }
}
