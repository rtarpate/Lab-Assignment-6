using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_Assignment_5
{


    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        private void ExitQuitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void SelectEmployeeFileButton_Click(object sender, EventArgs e)
        {
            SelectEmployeeFileForm form = new SelectEmployeeFileForm();
            form.Show();
            this.Hide();
        }

        private void EmployeeManagementFormButton_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void ErrorDisplayLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
