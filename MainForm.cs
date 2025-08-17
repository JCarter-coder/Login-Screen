using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using User;
using Authentication;

namespace Login_Screen
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Initialize the form with these default values
            textBoxMain.Text = "Please log in...";
            buttonLogin.Visible = true;
            buttonLogOff.Visible = false;
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            using (FormInput formInput = new FormInput())
            {
                // Show the input form as a dialog
                if (formInput.ShowDialog() == DialogResult.OK)
                {
                    // Get the input values from the FormInput form
                    string username = formInput.usernameInput;
                    string password = formInput.passwordInput;
                    
                    // Display the student's information in a message box
                    MessageBox.Show("User Authenticated!");

                    // Once logged in, remove login button and show log off button
                    buttonLogOff.Visible = true;
                    buttonLogin.Visible = false;
                    textBoxMain.Text = $"Welcome, {username}!\r\nYou are logged in successfully.";
                }
            }
        }

        private void buttonLogOff_Click(object sender, EventArgs e)
        {
            // Reset the text box and the buttons
            MainForm_Load(sender, e);
        }
    }
}
