using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

namespace Lab_Assignment_5
{
    public partial class SelectEmployeeFileForm : Form
    {
        private string currentFilePath = string.Empty;

        public SelectEmployeeFileForm()
        {
            InitializeComponent();
            RefreshEmployeeList(); 
        }


        private void SelectFileForUseButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Text Files (*.txt)|*.txt";
                ofd.Title = "Select employee file";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = ofd.FileName;
                    GlobalState.SelectedEmployeeFilePath = currentFilePath;

                    CurrentSelectedFileLable.Text = currentFilePath;
                    SelectedFilePathTextBox.Text = currentFilePath;

                    ShowStatus("Existing file selected.", true);

                    RefreshEmployeeList();
                }
                else
                {
                    ShowStatus("No file selected.", false);
                }
            }
        }


        private void CreateNewFileButton_Click(object sender, EventArgs e)
        {
            try
            {
                string fileName = textBox1.Text.Trim();

                if (string.IsNullOrEmpty(fileName))
                {
                    MessageBox.Show("Please enter a file name.");
                    return;
                }


                string documentsFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                string fullPath = Path.Combine(documentsFolder, fileName + ".txt");

                File.WriteAllText(fullPath, "");

                currentFilePath = fullPath;
                GlobalState.SelectedEmployeeFilePath = fullPath;

                CurrentSelectedFileLable.Text = fullPath;
                SelectedFilePathTextBox.Text = fullPath;

                MessageBox.Show("File created at:\n" + fullPath);

                RefreshEmployeeList(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating file:\n" + ex.Message);
            }
        }


        private void UpdatePrintChangesMadeToFileButton_Click(object sender, EventArgs e)
        {
            string path = GlobalState.SelectedEmployeeFilePath;

            if (string.IsNullOrWhiteSpace(path))
            {
                ShowStatus("No file selected.", false);
                return;
            }

            try
            {

                List<Employee> employees = Employee.LoadAllFromFile(path);


                using (StreamWriter sw = new StreamWriter(path, false))
                {
                    foreach (var emp in employees)
                    {
                        sw.WriteLine("[Employee]");
                        sw.WriteLine($"Type: {emp.Type}");
                        sw.WriteLine($"EmployeeID: {emp.EmployeeID}");
                        sw.WriteLine($"FirstName: {emp.FirstName}");
                        sw.WriteLine($"LastName: {emp.LastName}");
                        sw.WriteLine($"SSN: {emp.SSN}");

                        if (emp.Type == EmployeeType.Salary)
                        {
                            sw.WriteLine($"SalaryPerYear: {emp.SalaryPerYear}");
                        }
                        else if (emp.Type == EmployeeType.Hourly)
                        {
                            sw.WriteLine($"HourlyRate: {emp.HourlyRate}");
                            sw.WriteLine($"OvertimeRate: {emp.OvertimeRate}");
                        }
                        else if (emp.Type == EmployeeType.Commission)
                        {
                            sw.WriteLine($"CommissionRate: {emp.CommissionRate}");
                            if (emp.Sales != null && emp.Sales.Count > 0)
                                sw.WriteLine($"Sales: {string.Join(',', emp.Sales)}");
                        }

                        sw.WriteLine();
                    }
                }

                ShowStatus("File updated with latest employee data.", true);

                RefreshEmployeeList();
            }
            catch (Exception ex)
            {
                ShowStatus("Error updating file: " + ex.Message, false);
            }
        }


        private void CloseCurrentFileButton_Click(object sender, EventArgs e)
        {
            currentFilePath = "";
            GlobalState.SelectedEmployeeFilePath = "";

            SelectedFilePathTextBox.Text = "";
            CurrentSelectedFileLable.Text = "";
            EmployeeFileListBox.Items.Clear();

            ShowStatus("Current file closed.", true);
        }


        private void RefreshEmployeeList()
        {
            EmployeeFileListBox.Items.Clear();

            string path = GlobalState.SelectedEmployeeFilePath;

            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                return;

            try
            {
                var employees = Employee.LoadAllFromFile(path);

                foreach (var emp in employees)
                {
                    EmployeeFileListBox.Items.Add(
                        $"{emp.FirstName} {emp.LastName} (ID: {emp.EmployeeID})"
                    );
                }
            }
            catch (Exception ex)
            {
                ErrorDisplayLabel.Text = "Error loading list: " + ex.Message;
                ErrorDisplayLabel.ForeColor = Color.Red;
            }
        }


        private void MainMenuFormButton_Click(object sender, EventArgs e)
        {
            MainMenuForm menu = new MainMenuForm();
            menu.Show();
            this.Close();
        }

        private void EmployeeManagementFormButton_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Close();
        }


        private void ShowStatus(string message, bool success)
        {
            ErrorDisplayLabel.Text = message;
            ErrorDisplayLabel.ForeColor = success ? Color.Green : Color.Red;
        }


        private void ErrorDisplayLabel_Click(object sender, EventArgs e)
        {

        }
        private void SelectedFilePathTextBox_TextChanged(object sender, EventArgs e)
        {

        }
        private void CurrentSelectedFileLable_Click(object sender, EventArgs e)
        {

        }
        private void EmployeeFileListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e) 
        {

        }
    }
}
