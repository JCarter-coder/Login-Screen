using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login_Screen
{
    public partial class FormInput : Form
    {
        public string usernameInput => textBoxUserName.Text;
        public string passwordInput => textBoxPassword.Text;

        
        public FormInput()
        {
            InitializeComponent();
            this.Controls.Add(textBoxUserName);
            this.Controls.Add(textBoxPassword);
        }

        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            // Set the dialog result to OK when the button is clicked
            DialogResult = DialogResult.OK; 
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            // Set the dialog result to Cancel when the button is clicked
            DialogResult = DialogResult.Cancel;
        }
    }
}
