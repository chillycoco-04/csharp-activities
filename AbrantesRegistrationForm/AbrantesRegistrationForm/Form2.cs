using AbrantesRegistrationForm.Models;
using AbrantesRegistrationForm.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AbrantesRegistrationForm
{
    public partial class mainForm : Form
    {
        public mainForm()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form registrationForm = new registrationForm();
            registrationForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            JsonService service = new JsonService();

            bool isValid = service.ValidateUser(usernameBox.Text, passwordBox.Text);

            if (isValid)
            {
                // Get full user data
                User user = service.GetUser(usernameBox.Text);

                MessageBox.Show("Login Successful!");

                // Open read-only form and pass user
               Form savedUserForm = new savedUserForm(user);
                savedUserForm.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password");
            }
        }

        private void passTime_Tick(object sender, EventArgs e)
        {
            passwordBox.UseSystemPasswordChar = true;
            passTime.Start();
        }

        private void passRevButt_Click(object sender, EventArgs e)
        {
            passwordBox.UseSystemPasswordChar = false;
            passTime.Start();
        }
    }
}
