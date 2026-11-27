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
    public partial class savedUserForm : Form
    {
        private User currentUser;
        public savedUserForm(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void savedUserForm_Load(object sender, EventArgs e)
        {
            lastnameBox.Text = currentUser.LastName;
            firstNameBox.Text = currentUser.FirstName;
            middleNameBox.Text = currentUser.MiddleName;
            birthdatePicker.Text = currentUser.Birthdate.ToString();
            ageBox.Text = currentUser.Age.ToString();

            genderCombo.Text = currentUser.Gender;
            civilCombo.Text = currentUser.CivilStatus;
            citizenCombo.Text = currentUser.Citizenship;

            streetBox.Text = currentUser.Street;
            barangayBox.Text = currentUser.Barangay;
            municipalityBox.Text = currentUser.Municipality;
            provinceBox.Text = currentUser.Province;
            countryCombo.Text = currentUser.Country;
            zipBox.Text = currentUser.ZipCode;

            contactBox.Text = currentUser.ContactNumber;
            emailBox.Text = currentUser.Email;

            personEmergencyBox.Text = currentUser.EmergencyPerson;
            contactEmergencyBox.Text = currentUser.EmergencyContact;

            heightBox.Text = currentUser.Height;
            weightBox.Text = currentUser.Weight;
            bloodCombo.Text = currentUser.BloodType;
            religionBox.Text = currentUser.Religion;
            languageBox.Text = currentUser.Language;

            fatherNameBox.Text = currentUser.FatherName;
            fatherOccupationBox.Text = currentUser.FatherOccupation;
            motherNameBox.Text = currentUser.MotherName;
            motherOccupationBox.Text = currentUser.MotherOccupation;

            usernameBox.Text = currentUser.Username;
            passwordBox.Text = currentUser.Password;
        }

        private void passRevButt_Click(object sender, EventArgs e)
        {
            passwordBox.UseSystemPasswordChar = false;
            passTime.Start();
        }

        private void passTime_Tick(object sender, EventArgs e)
        {
            passwordBox.UseSystemPasswordChar = true;
            passTime.Start();
        }

        private void backButt_Click(object sender, EventArgs e)
        {
            Form mainForm = new mainForm();
            mainForm.Show();
            this.Close();
        }

        private void delButt_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                   "Are you sure you want to delete this account?\nThis action cannot be undone.",
                   "Confirm Delete",
                   MessageBoxButtons.YesNo,
                   MessageBoxIcon.Warning
               );

            if (result == DialogResult.Yes)
            {
                JsonService service = new JsonService();

                bool success = service.DeleteUser(currentUser.Username);

                if (success)
                {
                    MessageBox.Show("Account deleted successfully.");
                    Form main = new mainForm();
                    main.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error deleting account.");
                }
            }
        }
    }
}
