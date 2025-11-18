namespace Lab_Assignment_5
{
    partial class SelectEmployeeFileForm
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
            ErrorDisplayLabel = new Label();
            SelectedFilePathTextBox = new TextBox();
            SelectFileForUseButton = new Button();
            CurrentSelectedFileLable = new Label();
            EmployeeFileListBox = new ListBox();
            UpdatePrintChangesMadeToFileButton = new Button();
            EmployeeManagementFormButton = new Button();
            MainMenuFormButton = new Button();
            CloseCurrentFileButton = new Button();
            CreateNewFileButton = new Button();
            EnterNewFileNameTextBox = new Label();
            textBox1 = new TextBox();
            SuspendLayout();

            ErrorDisplayLabel.AutoSize = false;
            ErrorDisplayLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            ErrorDisplayLabel.ForeColor = Color.Red;
            ErrorDisplayLabel.Location = new Point(12, 336);
            ErrorDisplayLabel.Name = "ErrorDisplayLabel";
            ErrorDisplayLabel.Size = new Size(480, 60); 
            ErrorDisplayLabel.TabIndex = 14;
            ErrorDisplayLabel.Text = "";  
            ErrorDisplayLabel.TextAlign = ContentAlignment.TopLeft;
            ErrorDisplayLabel.Click += ErrorDisplayLabel_Click;

            SelectedFilePathTextBox.BackColor = SystemColors.Info;
            SelectedFilePathTextBox.BorderStyle = BorderStyle.FixedSingle;
            SelectedFilePathTextBox.Location = new Point(10, 80);
            SelectedFilePathTextBox.Name = "SelectedFilePathTextBox";
            SelectedFilePathTextBox.Size = new Size(248, 23);
            SelectedFilePathTextBox.TabIndex = 15;
            SelectedFilePathTextBox.TextChanged += SelectedFilePathTextBox_TextChanged;

            SelectFileForUseButton.BackColor = Color.Red;
            SelectFileForUseButton.ForeColor = SystemColors.Control;
            SelectFileForUseButton.Location = new Point(12, 12);
            SelectFileForUseButton.Name = "SelectFileForUseButton";
            SelectFileForUseButton.Size = new Size(115, 47);
            SelectFileForUseButton.TabIndex = 16;
            SelectFileForUseButton.Text = "Select File for Use";
            SelectFileForUseButton.UseVisualStyleBackColor = false;
            SelectFileForUseButton.Click += SelectFileForUseButton_Click;

            CurrentSelectedFileLable.AutoSize = true;
            CurrentSelectedFileLable.ForeColor = SystemColors.Control;
            CurrentSelectedFileLable.Location = new Point(12, 62);
            CurrentSelectedFileLable.Name = "CurrentSelectedFileLable";
            CurrentSelectedFileLable.Size = new Size(118, 15);
            CurrentSelectedFileLable.TabIndex = 17;
            CurrentSelectedFileLable.Text = "Current Selected File:";
            CurrentSelectedFileLable.Click += CurrentSelectedFileLable_Click;

            EmployeeFileListBox.FormattingEnabled = true;
            EmployeeFileListBox.ItemHeight = 15;
            EmployeeFileListBox.Location = new Point(512, 12);
            EmployeeFileListBox.Name = "EmployeeFileListBox";
            EmployeeFileListBox.Size = new Size(386, 229);
            EmployeeFileListBox.TabIndex = 38;
            EmployeeFileListBox.SelectedIndexChanged += EmployeeFileListBox_SelectedIndexChanged;

            UpdatePrintChangesMadeToFileButton.BackColor = Color.Red;
            UpdatePrintChangesMadeToFileButton.ForeColor = SystemColors.ButtonFace;
            UpdatePrintChangesMadeToFileButton.Location = new Point(406, 12);
            UpdatePrintChangesMadeToFileButton.Name = "UpdatePrintChangesMadeToFileButton";
            UpdatePrintChangesMadeToFileButton.Size = new Size(100, 64);
            UpdatePrintChangesMadeToFileButton.TabIndex = 41;
            UpdatePrintChangesMadeToFileButton.Text = "Update/Print Changes Made to File";
            UpdatePrintChangesMadeToFileButton.UseVisualStyleBackColor = false;
            UpdatePrintChangesMadeToFileButton.Click += UpdatePrintChangesMadeToFileButton_Click;
            EmployeeManagementFormButton.BackColor = Color.Red;
            EmployeeManagementFormButton.ForeColor = SystemColors.Control;
            EmployeeManagementFormButton.Location = new Point(242, 385);
            EmployeeManagementFormButton.Name = "EmployeeManagementFormButton";
            EmployeeManagementFormButton.Size = new Size(226, 103);
            EmployeeManagementFormButton.TabIndex = 43;
            EmployeeManagementFormButton.Text = "Employee Management Form";
            EmployeeManagementFormButton.UseVisualStyleBackColor = false;
            EmployeeManagementFormButton.Click += EmployeeManagementFormButton_Click;

            MainMenuFormButton.BackColor = Color.Red;
            MainMenuFormButton.ForeColor = SystemColors.Control;
            MainMenuFormButton.Location = new Point(10, 385);
            MainMenuFormButton.Name = "MainMenuFormButton";
            MainMenuFormButton.Size = new Size(226, 103);
            MainMenuFormButton.TabIndex = 42;
            MainMenuFormButton.Text = "Main Menu Form";
            MainMenuFormButton.UseVisualStyleBackColor = false;
            MainMenuFormButton.Click += MainMenuFormButton_Click;

            CloseCurrentFileButton.BackColor = Color.Red;
            CloseCurrentFileButton.ForeColor = SystemColors.Control;
            CloseCurrentFileButton.Location = new Point(133, 12);
            CloseCurrentFileButton.Name = "CloseCurrentFileButton";
            CloseCurrentFileButton.Size = new Size(115, 47);
            CloseCurrentFileButton.TabIndex = 44;
            CloseCurrentFileButton.Text = "Close Current File";
            CloseCurrentFileButton.UseVisualStyleBackColor = false;
            CloseCurrentFileButton.Click += CloseCurrentFileButton_Click;

            CreateNewFileButton.BackColor = Color.Red;
            CreateNewFileButton.ForeColor = SystemColors.Control;
            CreateNewFileButton.Location = new Point(10, 109);
            CreateNewFileButton.Name = "CreateNewFileButton";
            CreateNewFileButton.Size = new Size(115, 47);
            CreateNewFileButton.TabIndex = 45;
            CreateNewFileButton.Text = "Create New File";
            CreateNewFileButton.UseVisualStyleBackColor = false;
            CreateNewFileButton.Click += CreateNewFileButton_Click;

            EnterNewFileNameTextBox.AutoSize = true;
            EnterNewFileNameTextBox.ForeColor = SystemColors.Control;
            EnterNewFileNameTextBox.Location = new Point(12, 159);
            EnterNewFileNameTextBox.Name = "EnterNewFileNameTextBox";
            EnterNewFileNameTextBox.Size = new Size(120, 15);
            EnterNewFileNameTextBox.TabIndex = 47;
            EnterNewFileNameTextBox.Text = "Enter New File Name:";

            textBox1.BackColor = SystemColors.Info;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(12, 177);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(248, 23);
            textBox1.TabIndex = 46;
            textBox1.TextChanged += textBox1_TextChanged;
 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(910, 500);
            Controls.Add(EnterNewFileNameTextBox);
            Controls.Add(textBox1);
            Controls.Add(CreateNewFileButton);
            Controls.Add(CloseCurrentFileButton);
            Controls.Add(EmployeeManagementFormButton);
            Controls.Add(MainMenuFormButton);
            Controls.Add(UpdatePrintChangesMadeToFileButton);
            Controls.Add(EmployeeFileListBox);
            Controls.Add(CurrentSelectedFileLable);
            Controls.Add(SelectFileForUseButton);
            Controls.Add(SelectedFilePathTextBox);
            Controls.Add(ErrorDisplayLabel);
            Name = "SelectEmployeeFileForm";
            Text = "SelectEmployeeFileForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label ErrorDisplayLabel;
        private TextBox SelectedFilePathTextBox;
        private Button SelectFileForUseButton;
        private Label CurrentSelectedFileLable;
        private ListBox EmployeeFileListBox;
        private Button UpdatePrintChangesMadeToFileButton;
        private Button EmployeeManagementFormButton;
        private Button MainMenuFormButton;
        private Button CloseCurrentFileButton;
        private Button CreateNewFileButton;
        private Label EnterNewFileNameTextBox;
        private TextBox textBox1;
    }
}