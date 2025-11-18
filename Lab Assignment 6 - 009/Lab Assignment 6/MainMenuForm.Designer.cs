namespace Lab_Assignment_5
{
    partial class MainMenuForm
    {

        private System.ComponentModel.IContainer components = null;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code


        private void InitializeComponent()
        {
            ExitQuitButton = new Button();
            SelectEmployeeFileButton = new Button();
            EmployeeManagementFormButton = new Button();
            AllCommissionEmployeesLabel = new Label();
            ErrorDisplayLabel = new Label();
            SuspendLayout();
            ExitQuitButton.BackColor = Color.Red;
            ExitQuitButton.ForeColor = SystemColors.Control;
            ExitQuitButton.Location = new Point(12, 335);
            ExitQuitButton.Name = "ExitQuitButton";
            ExitQuitButton.Size = new Size(226, 103);
            ExitQuitButton.TabIndex = 9;
            ExitQuitButton.Text = "Exit/Quit";
            ExitQuitButton.UseVisualStyleBackColor = false;
            ExitQuitButton.Click += ExitQuitButton_Click;

            SelectEmployeeFileButton.BackColor = Color.Red;
            SelectEmployeeFileButton.ForeColor = SystemColors.Control;
            SelectEmployeeFileButton.Location = new Point(244, 335);
            SelectEmployeeFileButton.Name = "SelectEmployeeFileButton";
            SelectEmployeeFileButton.Size = new Size(226, 103);
            SelectEmployeeFileButton.TabIndex = 10;
            SelectEmployeeFileButton.Text = "Select Employee File";
            SelectEmployeeFileButton.UseVisualStyleBackColor = false;
            SelectEmployeeFileButton.Click += SelectEmployeeFileButton_Click;

            EmployeeManagementFormButton.BackColor = Color.Red;
            EmployeeManagementFormButton.ForeColor = SystemColors.Control;
            EmployeeManagementFormButton.Location = new Point(476, 335);
            EmployeeManagementFormButton.Name = "EmployeeManagementFormButton";
            EmployeeManagementFormButton.Size = new Size(226, 103);
            EmployeeManagementFormButton.TabIndex = 11;
            EmployeeManagementFormButton.Text = "Employee Management Form";
            EmployeeManagementFormButton.UseVisualStyleBackColor = false;
            EmployeeManagementFormButton.Click += EmployeeManagementFormButton_Click;

            AllCommissionEmployeesLabel.AutoSize = true;
            AllCommissionEmployeesLabel.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            AllCommissionEmployeesLabel.ForeColor = SystemColors.Control;
            AllCommissionEmployeesLabel.Location = new Point(12, 9);
            AllCommissionEmployeesLabel.Name = "AllCommissionEmployeesLabel";
            AllCommissionEmployeesLabel.Size = new Size(720, 46);
            AllCommissionEmployeesLabel.TabIndex = 12;
            AllCommissionEmployeesLabel.Text = "Employee Management System Main Menu ";

            ErrorDisplayLabel.AutoSize = false;
            ErrorDisplayLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            ErrorDisplayLabel.ForeColor = Color.Red;
            ErrorDisplayLabel.Location = new Point(12, 286);
            ErrorDisplayLabel.Name = "ErrorDisplayLabel";
            ErrorDisplayLabel.Size = new Size(500, 50);
            ErrorDisplayLabel.TabIndex = 13;
            ErrorDisplayLabel.Text = ""; 
            ErrorDisplayLabel.TextAlign = ContentAlignment.TopLeft;
            ErrorDisplayLabel.Click += ErrorDisplayLabel_Click;
  
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(ErrorDisplayLabel);
            Controls.Add(AllCommissionEmployeesLabel);
            Controls.Add(EmployeeManagementFormButton);
            Controls.Add(SelectEmployeeFileButton);
            Controls.Add(ExitQuitButton);
            Name = "MainMenuForm";
            Text = "MainMenuForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ExitQuitButton;
        private Button SelectEmployeeFileButton;
        private Button EmployeeManagementFormButton;
        private Label AllCommissionEmployeesLabel;
        private Label ErrorDisplayLabel;
    }
}