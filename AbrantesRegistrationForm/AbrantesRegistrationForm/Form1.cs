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
    public partial class registrationForm : Form
    {
        public registrationForm()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            StringBuilder errorThreshold = new StringBuilder();
            int selectedYear = birthdatePicker.Value.Year;
            int todayYear = DateTime.Now.Year;
            if (string.IsNullOrWhiteSpace(lastnameBox.Text)) {
                errorThreshold.AppendLine("*Last Name is Required.");
            }
            if (string.IsNullOrWhiteSpace(firstNameBox.Text))
            {
                errorThreshold.AppendLine("*First Name is Required.");
            }
            if (string.IsNullOrWhiteSpace(middleNameBox.Text))
            {
                errorThreshold.AppendLine("*Middle Name is Required.");
            }
            if (selectedYear == todayYear)
            {
                errorThreshold.AppendLine("*Selected Year is the same as Today's year.");
            }
            if (genderCombo.SelectedIndex == -1)
            {
                errorThreshold.AppendLine("*Gender is Required.");
            }
            if (civilCombo.SelectedIndex == -1)
            {
                errorThreshold.AppendLine("*Civil Status is Required.");
            }
            if (citizenCombo.SelectedIndex == -1)
            {
                errorThreshold.AppendLine("*Citizenship is Required.");
            }
            if (string.IsNullOrWhiteSpace(streetBox.Text))
            {
                errorThreshold.AppendLine("*Street/Subdivision is Required.");
            }
            if (string.IsNullOrWhiteSpace(barangayBox.Text))
            {
                errorThreshold.AppendLine("*Barangay is Required.");
            }
            if (string.IsNullOrWhiteSpace(municipalityBox.Text))
            {
                errorThreshold.AppendLine("*Municipality/City is Required.");
            }
            if (string.IsNullOrWhiteSpace(provinceBox.Text))
            {
                errorThreshold.AppendLine("*Province is Required.");
            }
            if (countryCombo.SelectedIndex == -1)
            {
                errorThreshold.AppendLine("*Country is Required.");
            }
            if (string.IsNullOrWhiteSpace(zipBox.Text))
            {
                errorThreshold.AppendLine("*Zip Code is Required.");
            }
            else if (!int.TryParse(zipBox.Text,out int zipHolder))
            {
                errorThreshold.AppendLine("*Zip Code Invalid Input.");
            }
            if (string.IsNullOrWhiteSpace(contactBox.Text))
            {
                errorThreshold.AppendLine("*Contact Number is Required.");
            }
            else if (!contactBox.Text.All(char.IsDigit)) 
            {
                errorThreshold.AppendLine("*Contact Number Invalid Input.");
            }
            else if (contactBox.Text.Length < 11)
            {
                errorThreshold.AppendLine("*Contact Number needs 11 numbers.");
            }
            if (string.IsNullOrWhiteSpace(emailBox.Text))
            {
                errorThreshold.AppendLine("*Email Address is Required.");
            }
            if (string.IsNullOrWhiteSpace(personEmergencyBox.Text))
            {
                errorThreshold.AppendLine("*Emergency Person is Required.");
            }
            if (string.IsNullOrWhiteSpace(contactEmergencyBox.Text))
            {
                errorThreshold.AppendLine("*Emergency Number is Required.");
            }
            else if (!contactEmergencyBox.Text.All(char.IsDigit))
            {
                errorThreshold.AppendLine("*Emergency Number Invalid Input.");
            }
            else if (contactEmergencyBox.Text.Length < 11)
            {
                errorThreshold.AppendLine("*Emergency Contact Number needs 11 numbers.");
            }
            if (string.IsNullOrWhiteSpace(heightBox.Text))
            {
                errorThreshold.AppendLine("*Height is Required.");
            }
            else if (!int.TryParse(heightBox.Text, out int heightHolder))
            {
                errorThreshold.AppendLine("*Height Invalid Input.");
            }
            if (string.IsNullOrWhiteSpace(weightBox.Text))
            {
                errorThreshold.AppendLine("*Weight is Required.");
            }
            else if (!int.TryParse(weightBox.Text, out int weightHolder))
            {
                errorThreshold.AppendLine("*Weight Invalid Input.");
            }
            if (bloodCombo.SelectedIndex == -1)
            {
                errorThreshold.AppendLine("*BloodType is Required.");
            }
            if (string.IsNullOrWhiteSpace(religionBox.Text))
            {
                errorThreshold.AppendLine("*Religion is Required.");
            }
            if(string.IsNullOrWhiteSpace(languageBox.Text))
            {
                errorThreshold.AppendLine("*Religion is Required.");
            }
            if (string.IsNullOrWhiteSpace(fatherNameBox.Text))
            {
                errorThreshold.AppendLine("*Father's Name is Required.");
            }
            if (string.IsNullOrWhiteSpace(fatherOccupationBox.Text))
            {
                errorThreshold.AppendLine("*Father's Occupation is Required.");
            }
            if (string.IsNullOrWhiteSpace(motherNameBox.Text))
            {
                errorThreshold.AppendLine("*Mother's Name is Required.");
            }
            if (string.IsNullOrWhiteSpace(motherOccupationBox.Text))
            {
                errorThreshold.AppendLine("*Mother's Occupation is Required.");
            }
            if (string.IsNullOrWhiteSpace(usernameBox.Text))
            {
                errorThreshold.AppendLine("*Username is Required.");
            }
            if (string.IsNullOrWhiteSpace(passwordBox.Text))
            {
                errorThreshold.AppendLine("*Password is Required.");
            }
            if (string.IsNullOrWhiteSpace(confirmPassBox.Text))
            {
                errorThreshold.AppendLine("*Confirm Password is Required.");
            }
            else if (passwordBox.Text!=confirmPassBox.Text)
            {
                errorThreshold.AppendLine("*Password not Matched.");
            }
            if (errorThreshold.Length > 0)
            {
                    MessageBox.Show(
                    errorThreshold.ToString(),
                    "Validation Errors",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                    return;
            }
            else
            {
                JsonService service = new JsonService();

                User newUser = new User
                {
                    LastName = lastnameBox.Text,
                    FirstName = firstNameBox.Text,
                    MiddleName = middleNameBox.Text,
                    Birthdate = birthdatePicker.Value,
                    Age = int.Parse(ageBox.Text),
                    Gender = genderCombo.Text,
                    CivilStatus = civilCombo.Text,
                    Citizenship = citizenCombo.Text,

                    Street = streetBox.Text,
                    Barangay = barangayBox.Text,
                    Municipality = municipalityBox.Text,
                    Province = provinceBox.Text,
                    Country = countryCombo.Text,
                    ZipCode = zipBox.Text,

                    ContactNumber = contactBox.Text,
                    Email = emailBox.Text,

                    EmergencyPerson = personEmergencyBox.Text,
                    EmergencyContact = contactEmergencyBox.Text,

                    Height = heightBox.Text,
                    Weight = weightBox.Text,
                    BloodType = bloodCombo.Text,
                    Religion = religionBox.Text,
                    Language = languageBox.Text,

                    FatherName = fatherNameBox.Text,
                    FatherOccupation = fatherOccupationBox.Text,
                    MotherName = motherNameBox.Text,
                    MotherOccupation = motherOccupationBox.Text,

                    Username = usernameBox.Text,
                    Password = passwordBox.Text
                };

                bool success = service.AddUser(newUser);

                if (success)
                {
                    DialogResult result = MessageBox.Show(
                        "Registration Successful!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    if (result == DialogResult.OK)
                    {
                        Form main = new mainForm();
                        main.Show();
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Username already exists!");
                }
            }
        }

        private void birthdatePicker_ValueChanged(object sender, EventArgs e)
        {
            int age = DateTime.Now.Year - birthdatePicker.Value.Year;
            if (birthdatePicker.Value.Month < DateTime.Now.Month)
            {
                age++;
            }
            else if (birthdatePicker.Value.Month == DateTime.Now.Month)
            {
                if (birthdatePicker.Value.Day <= DateTime.Now.Day)
                {
                    age++;
                }
            }
            ageBox.Text = age.ToString();
        }

        private void backButt_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Unsaved data will be lost, Continue?",
            "Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Form mainForm = new mainForm();
                mainForm.Show();
                this.Close();
            }
           
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            passwordBox.UseSystemPasswordChar = false;
            confirmPassBox.UseSystemPasswordChar = false;
            passTime.Start();
        }

        private void passTime_Tick(object sender, EventArgs e)
        {
            passwordBox.UseSystemPasswordChar = true;
            confirmPassBox.UseSystemPasswordChar = true;
            passTime.Start();
        }

        private void registrationForm_Load(object sender, EventArgs e)
        {

        }
    }
}
