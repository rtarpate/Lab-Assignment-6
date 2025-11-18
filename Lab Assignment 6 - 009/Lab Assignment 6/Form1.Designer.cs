namespace Lab_Assignment_5
{
    partial class Form1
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
            SalaryEmployeesListBox = new ListBox();
            AllSalaryEmployeesLabelLabel = new Label();
            AllHourlyEmployeesLabel = new Label();
            HourlyEmployeesListBox = new ListBox();
            AllCommissionEmployeesLabel = new Label();
            CommissionEmployeesListBox = new ListBox();
            TotalNumberOfEmplyeesLabel = new Label();
            TotalNumberOfEmployeeNumberLabel = new Label();
            AddNewEmployeeLabel = new Label();
            FirstNameTextBox = new TextBox();
            FirstNameLabel = new Label();
            LastNameLabel = new Label();
            LastNameTextBox = new TextBox();
            SSNNumberLabel = new Label();
            SSNTextBox = new TextBox();
            AddEmployeeButton = new Button();
            SalaryRadioButton = new RadioButton();
            HourlyRadioButton = new RadioButton();
            CommissionRadioButton = new RadioButton();
            AllCurrentEmployeesLabel = new Label();
            AllCurrentEmployeeListBox = new ListBox();
            SalaryPerYearLabel = new Label();
            SalaryPerYearTextBox = new TextBox();
            HourlyPayRateLabel = new Label();
            HourlyPayRateTextBox = new TextBox();
            HourlyOverTimePayRateTextBox = new TextBox();
            HourlyOverTimePayRateLabel = new Label();
            CommissionRateLabel = new Label();
            CommissionRateTextBox = new TextBox();
            EmployeeIDALabel = new Label();
            EmployeeIDNumberALabel = new Label();
            EmployeeIDNumberBLabel = new Label();
            EmployeeIDBLabel = new Label();
            EmployeeIDNumberCLabel = new Label();
            EmployeeIDCLabel = new Label();
            AdvanceEmployeeViewLabel = new Label();
            AdvanceEmployeeViewListBox = new ListBox();
            InputEmployeeIDNumberLabel = new Label();
            InputEmployeeIDNumberTextBox = new TextBox();
            ViewEmployeeInformationButton = new Button();
            AddSaleToEmployeeButton = new Button();
            InputEmployeeIDNumberTextBox2 = new TextBox();
            InputEmployeeIDNumberLabel2 = new Label();
            AllCurrentSalesListBox = new ListBox();
            AllCurrentSalesLabel = new Label();
            ErrorDisplayLabel = new Label();
            MainMenuFormButton = new Button();
            SelectEmployeeFileButton = new Button();
            SuspendLayout();

            SalaryEmployeesListBox.FormattingEnabled = true;
            SalaryEmployeesListBox.ItemHeight = 15;
            SalaryEmployeesListBox.Location = new Point(16, 27);
            SalaryEmployeesListBox.Name = "SalaryEmployeesListBox";
            SalaryEmployeesListBox.Size = new Size(120, 244);
            SalaryEmployeesListBox.TabIndex = 0;
            SalaryEmployeesListBox.SelectedIndexChanged += SalaryEmployeesListBox_SelectedIndexChanged;

            AllSalaryEmployeesLabelLabel.AutoSize = true;
            AllSalaryEmployeesLabelLabel.ForeColor = SystemColors.Control;
            AllSalaryEmployeesLabelLabel.Location = new Point(12, 9);
            AllSalaryEmployeesLabelLabel.Name = "AllSalaryEmployeesLabelLabel";
            AllSalaryEmployeesLabelLabel.Size = new Size(115, 15);
            AllSalaryEmployeesLabelLabel.TabIndex = 1;
            AllSalaryEmployeesLabelLabel.Text = "All Salary Employees";
            AllSalaryEmployeesLabelLabel.Click += AllSalaryEmployeesLabelLabel_Click;

            AllHourlyEmployeesLabel.AutoSize = true;
            AllHourlyEmployeesLabel.ForeColor = SystemColors.Control;
            AllHourlyEmployeesLabel.Location = new Point(152, 9);
            AllHourlyEmployeesLabel.Name = "AllHourlyEmployeesLabel";
            AllHourlyEmployeesLabel.Size = new Size(120, 15);
            AllHourlyEmployeesLabel.TabIndex = 3;
            AllHourlyEmployeesLabel.Text = "All Hourly Employees";
            AllHourlyEmployeesLabel.Click += AllHourlyEmployeesLabel_Click;

            HourlyEmployeesListBox.FormattingEnabled = true;
            HourlyEmployeesListBox.ItemHeight = 15;
            HourlyEmployeesListBox.Location = new Point(156, 27);
            HourlyEmployeesListBox.Name = "HourlyEmployeesListBox";
            HourlyEmployeesListBox.Size = new Size(120, 244);
            HourlyEmployeesListBox.TabIndex = 2;
            HourlyEmployeesListBox.SelectedIndexChanged += HourlyEmployeesListBox_SelectedIndexChanged;

            AllCommissionEmployeesLabel.AutoSize = true;
            AllCommissionEmployeesLabel.ForeColor = SystemColors.Control;
            AllCommissionEmployeesLabel.Location = new Point(295, 9);
            AllCommissionEmployeesLabel.Name = "AllCommissionEmployeesLabel";
            AllCommissionEmployeesLabel.Size = new Size(151, 15);
            AllCommissionEmployeesLabel.TabIndex = 5;
            AllCommissionEmployeesLabel.Text = "All Commission Employees";
            AllCommissionEmployeesLabel.Click += AllCommissionEmployeesLabel_Click;
 
            CommissionEmployeesListBox.FormattingEnabled = true;
            CommissionEmployeesListBox.ItemHeight = 15;
            CommissionEmployeesListBox.Location = new Point(307, 27);
            CommissionEmployeesListBox.Name = "CommissionEmployeesListBox";
            CommissionEmployeesListBox.Size = new Size(120, 244);
            CommissionEmployeesListBox.TabIndex = 4;
            CommissionEmployeesListBox.SelectedIndexChanged += CommissionEmployeesListBox_SelectedIndexChanged;
 
            TotalNumberOfEmplyeesLabel.AutoSize = true;
            TotalNumberOfEmplyeesLabel.ForeColor = SystemColors.Control;
            TotalNumberOfEmplyeesLabel.Location = new Point(616, 9);
            TotalNumberOfEmplyeesLabel.Name = "TotalNumberOfEmplyeesLabel";
            TotalNumberOfEmplyeesLabel.Size = new Size(149, 15);
            TotalNumberOfEmplyeesLabel.TabIndex = 6;
            TotalNumberOfEmplyeesLabel.Text = "Total Number of Employee";
            TotalNumberOfEmplyeesLabel.Click += TotalNumberOfEmplyeesLabel_Click;

            TotalNumberOfEmployeeNumberLabel.AutoSize = true;
            TotalNumberOfEmployeeNumberLabel.ForeColor = Color.Red;
            TotalNumberOfEmployeeNumberLabel.Location = new Point(616, 24);
            TotalNumberOfEmployeeNumberLabel.Name = "TotalNumberOfEmployeeNumberLabel";
            TotalNumberOfEmployeeNumberLabel.Size = new Size(25, 15);
            TotalNumberOfEmployeeNumberLabel.TabIndex = 7;
            TotalNumberOfEmployeeNumberLabel.Text = "000";
            TotalNumberOfEmployeeNumberLabel.Click += TotalNumberOfEmployeeNumberLabel_Click;

            AddNewEmployeeLabel.AutoSize = true;
            AddNewEmployeeLabel.ForeColor = SystemColors.Control;
            AddNewEmployeeLabel.Location = new Point(16, 274);
            AddNewEmployeeLabel.Name = "AddNewEmployeeLabel";
            AddNewEmployeeLabel.Size = new Size(111, 15);
            AddNewEmployeeLabel.TabIndex = 9;
            AddNewEmployeeLabel.Text = "Add New Employee";
            AddNewEmployeeLabel.Click += AddNewEmployeeLabel_Click;

            FirstNameTextBox.BackColor = SystemColors.Info;
            FirstNameTextBox.BorderStyle = BorderStyle.FixedSingle;
            FirstNameTextBox.Location = new Point(16, 319);
            FirstNameTextBox.Name = "FirstNameTextBox";
            FirstNameTextBox.Size = new Size(100, 23);
            FirstNameTextBox.TabIndex = 10;
            FirstNameTextBox.TextChanged += FirstNameTextBox_TextChanged;

            FirstNameLabel.AutoSize = true;
            FirstNameLabel.ForeColor = SystemColors.Control;
            FirstNameLabel.Location = new Point(16, 289);
            FirstNameLabel.Name = "FirstNameLabel";
            FirstNameLabel.Size = new Size(64, 15);
            FirstNameLabel.TabIndex = 11;
            FirstNameLabel.Text = "First Name";
            FirstNameLabel.Click += FirstNameLabel_Click;

            LastNameLabel.AutoSize = true;
            LastNameLabel.ForeColor = SystemColors.Control;
            LastNameLabel.Location = new Point(142, 289);
            LastNameLabel.Name = "LastNameLabel";
            LastNameLabel.Size = new Size(63, 15);
            LastNameLabel.TabIndex = 12;
            LastNameLabel.Text = "Last Name";
            LastNameLabel.Click += LastNameLabel_Click;

            LastNameTextBox.BorderStyle = BorderStyle.FixedSingle;
            LastNameTextBox.Location = new Point(138, 319);
            LastNameTextBox.Name = "LastNameTextBox";
            LastNameTextBox.Size = new Size(100, 23);
            LastNameTextBox.TabIndex = 13;
            LastNameTextBox.TextChanged += LastNameTextBox_TextChanged;

            SSNNumberLabel.AutoSize = true;
            SSNNumberLabel.ForeColor = SystemColors.Control;
            SSNNumberLabel.Location = new Point(264, 289);
            SSNNumberLabel.Name = "SSNNumberLabel";
            SSNNumberLabel.Size = new Size(75, 15);
            SSNNumberLabel.TabIndex = 14;
            SSNNumberLabel.Text = "SSN Number";
            SSNNumberLabel.Click += SSNNumberLabel_Click;

            SSNTextBox.BorderStyle = BorderStyle.FixedSingle;
            SSNTextBox.Location = new Point(268, 319);
            SSNTextBox.Name = "SSNTextBox";
            SSNTextBox.Size = new Size(100, 23);
            SSNTextBox.TabIndex = 15;
            SSNTextBox.TextChanged += SSNTextBox_TextChanged;

            AddEmployeeButton.BackColor = Color.Red;
            AddEmployeeButton.BackgroundImageLayout = ImageLayout.Center;
            AddEmployeeButton.ForeColor = SystemColors.Control;
            AddEmployeeButton.Location = new Point(12, 520);
            AddEmployeeButton.Name = "AddEmployeeButton";
            AddEmployeeButton.Size = new Size(120, 23);
            AddEmployeeButton.TabIndex = 16;
            AddEmployeeButton.Text = "Add Employee";
            AddEmployeeButton.UseVisualStyleBackColor = false;
            AddEmployeeButton.Click += AddEmployeeButton_Click;

            SalaryRadioButton.AutoSize = true;
            SalaryRadioButton.ForeColor = SystemColors.Control;
            SalaryRadioButton.Location = new Point(16, 376);
            SalaryRadioButton.Name = "SalaryRadioButton";
            SalaryRadioButton.Size = new Size(56, 19);
            SalaryRadioButton.TabIndex = 17;
            SalaryRadioButton.TabStop = true;
            SalaryRadioButton.Text = "Salary";
            SalaryRadioButton.UseVisualStyleBackColor = true;
            SalaryRadioButton.CheckedChanged += SalaryRadioButton_CheckedChanged;

            HourlyRadioButton.AutoSize = true;
            HourlyRadioButton.ForeColor = SystemColors.Control;
            HourlyRadioButton.Location = new Point(16, 431);
            HourlyRadioButton.Name = "HourlyRadioButton";
            HourlyRadioButton.Size = new Size(61, 19);
            HourlyRadioButton.TabIndex = 18;
            HourlyRadioButton.TabStop = true;
            HourlyRadioButton.Text = "Hourly";
            HourlyRadioButton.UseVisualStyleBackColor = true;
            HourlyRadioButton.CheckedChanged += HourlyRadioButton_CheckedChanged;

            CommissionRadioButton.AutoSize = true;
            CommissionRadioButton.ForeColor = SystemColors.Control;
            CommissionRadioButton.Location = new Point(16, 485);
            CommissionRadioButton.Name = "CommissionRadioButton";
            CommissionRadioButton.Size = new Size(92, 19);
            CommissionRadioButton.TabIndex = 19;
            CommissionRadioButton.TabStop = true;
            CommissionRadioButton.Text = "Commission";
            CommissionRadioButton.UseVisualStyleBackColor = true;
            CommissionRadioButton.CheckedChanged += CommissionRadioButton_CheckedChanged;

            AllCurrentEmployeesLabel.AutoSize = true;
            AllCurrentEmployeesLabel.ForeColor = SystemColors.Control;
            AllCurrentEmployeesLabel.Location = new Point(474, 9);
            AllCurrentEmployeesLabel.Name = "AllCurrentEmployeesLabel";
            AllCurrentEmployeesLabel.Size = new Size(124, 15);
            AllCurrentEmployeesLabel.TabIndex = 21;
            AllCurrentEmployeesLabel.Text = "All Current Employees";
            AllCurrentEmployeesLabel.Click += AllCurrentEmployeesLabel_Click;

            AllCurrentEmployeeListBox.FormattingEnabled = true;
            AllCurrentEmployeeListBox.ItemHeight = 15;
            AllCurrentEmployeeListBox.Location = new Point(478, 27);
            AllCurrentEmployeeListBox.Name = "AllCurrentEmployeeListBox";
            AllCurrentEmployeeListBox.Size = new Size(120, 244);
            AllCurrentEmployeeListBox.TabIndex = 20;
            AllCurrentEmployeeListBox.SelectedIndexChanged += AllCurrentEmployeeListBox_SelectedIndexChanged;

            SalaryPerYearLabel.AutoSize = true;
            SalaryPerYearLabel.ForeColor = SystemColors.Control;
            SalaryPerYearLabel.Location = new Point(138, 354);
            SalaryPerYearLabel.Name = "SalaryPerYearLabel";
            SalaryPerYearLabel.Size = new Size(83, 15);
            SalaryPerYearLabel.TabIndex = 22;
            SalaryPerYearLabel.Text = "Salary Per Year";
            SalaryPerYearLabel.Click += SalaryPerYearLabel_Click;

            SalaryPerYearTextBox.BorderStyle = BorderStyle.FixedSingle;
            SalaryPerYearTextBox.Location = new Point(138, 372);
            SalaryPerYearTextBox.Name = "SalaryPerYearTextBox";
            SalaryPerYearTextBox.Size = new Size(100, 23);
            SalaryPerYearTextBox.TabIndex = 23;
            SalaryPerYearTextBox.TextChanged += SalaryPerYearTextBox_TextChanged;

            HourlyPayRateLabel.AutoSize = true;
            HourlyPayRateLabel.ForeColor = SystemColors.Control;
            HourlyPayRateLabel.Location = new Point(138, 409);
            HourlyPayRateLabel.Name = "HourlyPayRateLabel";
            HourlyPayRateLabel.Size = new Size(91, 15);
            HourlyPayRateLabel.TabIndex = 24;
            HourlyPayRateLabel.Text = "Hourly Pay Rate";
            HourlyPayRateLabel.Click += HourlyPayRateLabel_Click;

            HourlyPayRateTextBox.BorderStyle = BorderStyle.FixedSingle;
            HourlyPayRateTextBox.Location = new Point(138, 427);
            HourlyPayRateTextBox.Name = "HourlyPayRateTextBox";
            HourlyPayRateTextBox.Size = new Size(100, 23);
            HourlyPayRateTextBox.TabIndex = 25;
            HourlyPayRateTextBox.TextChanged += HourlyPayRateTextBox_TextChanged;

            HourlyOverTimePayRateTextBox.BorderStyle = BorderStyle.FixedSingle;
            HourlyOverTimePayRateTextBox.Location = new Point(264, 427);
            HourlyOverTimePayRateTextBox.Name = "HourlyOverTimePayRateTextBox";
            HourlyOverTimePayRateTextBox.Size = new Size(100, 23);
            HourlyOverTimePayRateTextBox.TabIndex = 27;
            HourlyOverTimePayRateTextBox.TextChanged += HourlyOverTimePayRateTextBox_TextChanged;

            HourlyOverTimePayRateLabel.AutoSize = true;
            HourlyOverTimePayRateLabel.ForeColor = SystemColors.Control;
            HourlyOverTimePayRateLabel.Location = new Point(264, 409);
            HourlyOverTimePayRateLabel.Name = "HourlyOverTimePayRateLabel";
            HourlyOverTimePayRateLabel.Size = new Size(146, 15);
            HourlyOverTimePayRateLabel.TabIndex = 26;
            HourlyOverTimePayRateLabel.Text = "Hourly OverTime Pay Rate";
            HourlyOverTimePayRateLabel.Click += HourlyOverTimePayRateLabel_Click;

            CommissionRateLabel.AutoSize = true;
            CommissionRateLabel.ForeColor = SystemColors.Control;
            CommissionRateLabel.Location = new Point(138, 463);
            CommissionRateLabel.Name = "CommissionRateLabel";
            CommissionRateLabel.Size = new Size(100, 15);
            CommissionRateLabel.TabIndex = 28;
            CommissionRateLabel.Text = "Commission Rate";
            CommissionRateLabel.Click += CommissionRateLabel_Click;

            CommissionRateTextBox.BorderStyle = BorderStyle.FixedSingle;
            CommissionRateTextBox.Location = new Point(138, 481);
            CommissionRateTextBox.Name = "CommissionRateTextBox";
            CommissionRateTextBox.Size = new Size(100, 23);
            CommissionRateTextBox.TabIndex = 29;
            CommissionRateTextBox.TextChanged += CommissionRateTextBox_TextChanged;

            EmployeeIDALabel.AutoSize = true;
            EmployeeIDALabel.ForeColor = SystemColors.Control;
            EmployeeIDALabel.Location = new Point(264, 354);
            EmployeeIDALabel.Name = "EmployeeIDALabel";
            EmployeeIDALabel.Size = new Size(77, 15);
            EmployeeIDALabel.TabIndex = 30;
            EmployeeIDALabel.Text = "EmployeeID#";
            EmployeeIDALabel.Click += EmployeeIDALabel_Click;

            EmployeeIDNumberALabel.AutoSize = true;
            EmployeeIDNumberALabel.ForeColor = SystemColors.Control;
            EmployeeIDNumberALabel.Location = new Point(269, 380);
            EmployeeIDNumberALabel.Name = "EmployeeIDNumberALabel";
            EmployeeIDNumberALabel.Size = new Size(25, 15);
            EmployeeIDNumberALabel.TabIndex = 31;
            EmployeeIDNumberALabel.Text = "000";
            EmployeeIDNumberALabel.Click += EmployeeIDNumberALabel_Click;

            EmployeeIDNumberBLabel.AutoSize = true;
            EmployeeIDNumberBLabel.ForeColor = SystemColors.Control;
            EmployeeIDNumberBLabel.Location = new Point(420, 435);
            EmployeeIDNumberBLabel.Name = "EmployeeIDNumberBLabel";
            EmployeeIDNumberBLabel.Size = new Size(25, 15);
            EmployeeIDNumberBLabel.TabIndex = 33;
            EmployeeIDNumberBLabel.Text = "000";
            EmployeeIDNumberBLabel.Click += EmployeeIDNumberBLabel_Click;

            EmployeeIDBLabel.AutoSize = true;
            EmployeeIDBLabel.ForeColor = SystemColors.Control;
            EmployeeIDBLabel.Location = new Point(416, 409);
            EmployeeIDBLabel.Name = "EmployeeIDBLabel";
            EmployeeIDBLabel.Size = new Size(77, 15);
            EmployeeIDBLabel.TabIndex = 32;
            EmployeeIDBLabel.Text = "EmployeeID#";
            EmployeeIDBLabel.Click += EmployeeIDBLabel_Click;

            EmployeeIDNumberCLabel.AutoSize = true;
            EmployeeIDNumberCLabel.ForeColor = SystemColors.Control;
            EmployeeIDNumberCLabel.Location = new Point(268, 489);
            EmployeeIDNumberCLabel.Name = "EmployeeIDNumberCLabel";
            EmployeeIDNumberCLabel.Size = new Size(25, 15);
            EmployeeIDNumberCLabel.TabIndex = 35;
            EmployeeIDNumberCLabel.Text = "000";
            EmployeeIDNumberCLabel.Click += EmployeeIDNumberCLabel_Click;

            EmployeeIDCLabel.AutoSize = true;
            EmployeeIDCLabel.ForeColor = SystemColors.Control;
            EmployeeIDCLabel.Location = new Point(264, 463);
            EmployeeIDCLabel.Name = "EmployeeIDCLabel";
            EmployeeIDCLabel.Size = new Size(77, 15);
            EmployeeIDCLabel.TabIndex = 34;
            EmployeeIDCLabel.Text = "EmployeeID#";
            EmployeeIDCLabel.Click += EmployeeIDCLabel_Click;

            AdvanceEmployeeViewLabel.AutoSize = true;
            AdvanceEmployeeViewLabel.ForeColor = SystemColors.Control;
            AdvanceEmployeeViewLabel.Location = new Point(883, 9);
            AdvanceEmployeeViewLabel.Name = "AdvanceEmployeeViewLabel";
            AdvanceEmployeeViewLabel.Size = new Size(136, 15);
            AdvanceEmployeeViewLabel.TabIndex = 36;
            AdvanceEmployeeViewLabel.Text = "Advance Employee View";
            AdvanceEmployeeViewLabel.Click += AdvanceEmployeeViewLabel_Click;

            AdvanceEmployeeViewListBox.FormattingEnabled = true;
            AdvanceEmployeeViewListBox.ItemHeight = 15;
            AdvanceEmployeeViewListBox.Location = new Point(883, 42);
            AdvanceEmployeeViewListBox.Name = "AdvanceEmployeeViewListBox";
            AdvanceEmployeeViewListBox.Size = new Size(375, 229);
            AdvanceEmployeeViewListBox.TabIndex = 37;
            AdvanceEmployeeViewListBox.SelectedIndexChanged += AdvanceEmployeeViewListBox_SelectedIndexChanged;

            InputEmployeeIDNumberLabel.AutoSize = true;
            InputEmployeeIDNumberLabel.ForeColor = SystemColors.Control;
            InputEmployeeIDNumberLabel.Location = new Point(766, 44);
            InputEmployeeIDNumberLabel.Name = "InputEmployeeIDNumberLabel";
            InputEmployeeIDNumberLabel.Size = new Size(111, 15);
            InputEmployeeIDNumberLabel.TabIndex = 38;
            InputEmployeeIDNumberLabel.Text = "Input Employee ID#";
            InputEmployeeIDNumberLabel.Click += InputEmployeeIDNumberLabel_Click;

            InputEmployeeIDNumberTextBox.BorderStyle = BorderStyle.FixedSingle;
            InputEmployeeIDNumberTextBox.Location = new Point(766, 62);
            InputEmployeeIDNumberTextBox.Name = "InputEmployeeIDNumberTextBox";
            InputEmployeeIDNumberTextBox.Size = new Size(100, 23);
            InputEmployeeIDNumberTextBox.TabIndex = 39;
            InputEmployeeIDNumberTextBox.TextChanged += InputEmployeeIDNumberTextBox_TextChanged;

            ViewEmployeeInformationButton.BackColor = Color.Red;
            ViewEmployeeInformationButton.ForeColor = SystemColors.ButtonFace;
            ViewEmployeeInformationButton.Location = new Point(766, 91);
            ViewEmployeeInformationButton.Name = "ViewEmployeeInformationButton";
            ViewEmployeeInformationButton.Size = new Size(100, 64);
            ViewEmployeeInformationButton.TabIndex = 40;
            ViewEmployeeInformationButton.Text = "View Employee Information";
            ViewEmployeeInformationButton.UseVisualStyleBackColor = false;
            ViewEmployeeInformationButton.Click += ViewEmployeeInformationButton_Click;

            AddSaleToEmployeeButton.BackColor = Color.Red;
            AddSaleToEmployeeButton.ForeColor = SystemColors.ControlLight;
            AddSaleToEmployeeButton.Location = new Point(766, 403);
            AddSaleToEmployeeButton.Name = "AddSaleToEmployeeButton";
            AddSaleToEmployeeButton.Size = new Size(100, 64);
            AddSaleToEmployeeButton.TabIndex = 45;
            AddSaleToEmployeeButton.Text = "Add Sale To Employee";
            AddSaleToEmployeeButton.UseVisualStyleBackColor = false;
            AddSaleToEmployeeButton.Click += AddSaleToEmployeeButton_Click;

            InputEmployeeIDNumberTextBox2.BorderStyle = BorderStyle.FixedSingle;
            InputEmployeeIDNumberTextBox2.Location = new Point(766, 374);
            InputEmployeeIDNumberTextBox2.Name = "InputEmployeeIDNumberTextBox2";
            InputEmployeeIDNumberTextBox2.Size = new Size(100, 23);
            InputEmployeeIDNumberTextBox2.TabIndex = 44;
            InputEmployeeIDNumberTextBox2.TextChanged += InputEmployeeIDNumberTextBox2_TextChanged;

            InputEmployeeIDNumberLabel2.AutoSize = true;
            InputEmployeeIDNumberLabel2.ForeColor = SystemColors.Control;
            InputEmployeeIDNumberLabel2.Location = new Point(766, 356);
            InputEmployeeIDNumberLabel2.Name = "InputEmployeeIDNumberLabel2";
            InputEmployeeIDNumberLabel2.Size = new Size(111, 15);
            InputEmployeeIDNumberLabel2.TabIndex = 43;
            InputEmployeeIDNumberLabel2.Text = "Input Employee ID#";
            InputEmployeeIDNumberLabel2.Click += InputEmployeeIDNumberLabel2_Click;

            AllCurrentSalesListBox.FormattingEnabled = true;
            AllCurrentSalesListBox.ItemHeight = 15;
            AllCurrentSalesListBox.Location = new Point(883, 354);
            AllCurrentSalesListBox.Name = "AllCurrentSalesListBox";
            AllCurrentSalesListBox.Size = new Size(375, 229);
            AllCurrentSalesListBox.TabIndex = 42;
            AllCurrentSalesListBox.SelectedIndexChanged += AllCurrentSalesListBox_SelectedIndexChanged;

            AllCurrentSalesLabel.AutoSize = true;
            AllCurrentSalesLabel.ForeColor = SystemColors.Control;
            AllCurrentSalesLabel.Location = new Point(883, 321);
            AllCurrentSalesLabel.Name = "AllCurrentSalesLabel";
            AllCurrentSalesLabel.Size = new Size(96, 15);
            AllCurrentSalesLabel.TabIndex = 41;
            AllCurrentSalesLabel.Text = "All Current Sales ";
            AllCurrentSalesLabel.Click += AllCurrentSalesLabel_Click;

            ErrorDisplayLabel.AutoSize = false;
            ErrorDisplayLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            ErrorDisplayLabel.ForeColor = Color.Red;
            ErrorDisplayLabel.Location = new Point(16, 582);
            ErrorDisplayLabel.Name = "ErrorDisplayLabel";
            ErrorDisplayLabel.Size = new Size(500, 46);   // height back to original
            ErrorDisplayLabel.TabIndex = 46;
            ErrorDisplayLabel.Text = ""; // empty on load
            ErrorDisplayLabel.TextAlign = ContentAlignment.TopLeft;
            ErrorDisplayLabel.Click += ErrorDisplayLabel_Click;

            MainMenuFormButton.BackColor = Color.Red;
            MainMenuFormButton.ForeColor = SystemColors.Control;
            MainMenuFormButton.Location = new Point(16, 631);
            MainMenuFormButton.Name = "MainMenuFormButton";
            MainMenuFormButton.Size = new Size(226, 103);
            MainMenuFormButton.TabIndex = 47;
            MainMenuFormButton.Text = "Main Menu Form";
            MainMenuFormButton.UseVisualStyleBackColor = false;
            MainMenuFormButton.Click += MainMenuFormButton_Click;

            SelectEmployeeFileButton.BackColor = Color.Red;
            SelectEmployeeFileButton.ForeColor = SystemColors.Control;
            SelectEmployeeFileButton.Location = new Point(248, 631);
            SelectEmployeeFileButton.Name = "SelectEmployeeFileButton";
            SelectEmployeeFileButton.Size = new Size(226, 103);
            SelectEmployeeFileButton.TabIndex = 48;
            SelectEmployeeFileButton.Text = "Select Employee File";
            SelectEmployeeFileButton.UseVisualStyleBackColor = false;
            SelectEmployeeFileButton.Click += SelectEmployeeFileButton_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(1270, 746);
            Controls.Add(SelectEmployeeFileButton);
            Controls.Add(MainMenuFormButton);
            Controls.Add(ErrorDisplayLabel);
            Controls.Add(AddSaleToEmployeeButton);
            Controls.Add(InputEmployeeIDNumberTextBox2);
            Controls.Add(InputEmployeeIDNumberLabel2);
            Controls.Add(AllCurrentSalesListBox);
            Controls.Add(AllCurrentSalesLabel);
            Controls.Add(ViewEmployeeInformationButton);
            Controls.Add(InputEmployeeIDNumberTextBox);
            Controls.Add(InputEmployeeIDNumberLabel);
            Controls.Add(AdvanceEmployeeViewListBox);
            Controls.Add(AdvanceEmployeeViewLabel);
            Controls.Add(EmployeeIDNumberCLabel);
            Controls.Add(EmployeeIDCLabel);
            Controls.Add(EmployeeIDNumberBLabel);
            Controls.Add(EmployeeIDBLabel);
            Controls.Add(EmployeeIDNumberALabel);
            Controls.Add(EmployeeIDALabel);
            Controls.Add(CommissionRateTextBox);
            Controls.Add(CommissionRateLabel);
            Controls.Add(HourlyOverTimePayRateTextBox);
            Controls.Add(HourlyOverTimePayRateLabel);
            Controls.Add(HourlyPayRateTextBox);
            Controls.Add(HourlyPayRateLabel);
            Controls.Add(SalaryPerYearTextBox);
            Controls.Add(SalaryPerYearLabel);
            Controls.Add(AllCurrentEmployeesLabel);
            Controls.Add(AllCurrentEmployeeListBox);
            Controls.Add(CommissionRadioButton);
            Controls.Add(HourlyRadioButton);
            Controls.Add(SalaryRadioButton);
            Controls.Add(AddEmployeeButton);
            Controls.Add(SSNTextBox);
            Controls.Add(SSNNumberLabel);
            Controls.Add(LastNameTextBox);
            Controls.Add(LastNameLabel);
            Controls.Add(FirstNameLabel);
            Controls.Add(FirstNameTextBox);
            Controls.Add(AddNewEmployeeLabel);
            Controls.Add(TotalNumberOfEmployeeNumberLabel);
            Controls.Add(TotalNumberOfEmplyeesLabel);
            Controls.Add(AllCommissionEmployeesLabel);
            Controls.Add(CommissionEmployeesListBox);
            Controls.Add(AllHourlyEmployeesLabel);
            Controls.Add(HourlyEmployeesListBox);
            Controls.Add(AllSalaryEmployeesLabelLabel);
            Controls.Add(SalaryEmployeesListBox);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox SalaryEmployeesListBox;
        private Label AllSalaryEmployeesLabelLabel;
        private Label AllHourlyEmployeesLabel;
        private ListBox HourlyEmployeesListBox;
        private Label AllCommissionEmployeesLabel;
        private ListBox CommissionEmployeesListBox;
        private Label TotalNumberOfEmplyeesLabel;
        private Label TotalNumberOfEmployeeNumberLabel;
        private Label AddNewEmployeeLabel;
        private TextBox FirstNameTextBox;
        private Label FirstNameLabel;
        private Label LastNameLabel;
        private TextBox LastNameTextBox;
        private Label SSNNumberLabel;
        private TextBox SSNTextBox;
        private Button AddEmployeeButton;
        private RadioButton SalaryRadioButton;
        private RadioButton HourlyRadioButton;
        private RadioButton CommissionRadioButton;
        private Label AllCurrentEmployeesLabel;
        private ListBox AllCurrentEmployeeListBox;
        private Label SalaryPerYearLabel;
        private TextBox SalaryPerYearTextBox;
        private Label HourlyPayRateLabel;
        private TextBox HourlyPayRateTextBox;
        private TextBox HourlyOverTimePayRateTextBox;
        private Label HourlyOverTimePayRateLabel;
        private Label CommissionRateLabel;
        private TextBox CommissionRateTextBox;
        private Label EmployeeIDALabel;
        private Label EmployeeIDNumberALabel;
        private Label EmployeeIDNumberBLabel;
        private Label EmployeeIDBLabel;
        private Label EmployeeIDNumberCLabel;
        private Label EmployeeIDCLabel;
        private Label AdvanceEmployeeViewLabel;
        private ListBox AdvanceEmployeeViewListBox;
        private Label InputEmployeeIDNumberLabel;
        private TextBox InputEmployeeIDNumberTextBox;
        private Button ViewEmployeeInformationButton;
        private Button AddSaleToEmployeeButton;
        private TextBox InputEmployeeIDNumberTextBox2;
        private Label InputEmployeeIDNumberLabel2;
        private ListBox AllCurrentSalesListBox;
        private Label AllCurrentSalesLabel;
        private Label ErrorDisplayLabel;
        private Button MainMenuFormButton;
        private Button SelectEmployeeFileButton;
    }
}
