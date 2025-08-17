using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace PharmacyManagement
{
    public partial class Register : Form
    {
        // Fields to store user input validation states
        private bool isNameValid = false;
        private bool isAgeValid = false;
        private bool isPhoneValid = false;
        private bool isAddressValid = false;

        public Register()
        {
            InitializeComponent();
            SetupInitialControls();
        }

        private void SetupInitialControls()
        {
            // Setup ComboBox items
            registerAs.Items.AddRange(new string[] { "Pharmacist", "Customer" });
            registerAs.SelectedIndex = 1; // Default to Customer

            // Set DateTimePicker maximum date to current date
            Birthday.MaxDate = DateTime.Today;
            Birthday.Value = DateTime.Today.AddYears(-18); // Default to 18 years ago

            // Set radio button default
            genderMale.Checked = true;
        }

        private void registerAs_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Additional logic can be added here if different registration types need different fields
            if (registerAs.SelectedItem.ToString() == "Pharmacist")
            {
                // Could add additional fields or validation for pharmacists
                MessageBox.Show("Note: Pharmacist registration requires additional verification.",
                    "Registration Type", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void namebox_TextChanged(object sender, EventArgs e)
        {
            string name = namebox.Text.Trim();
            isNameValid = !string.IsNullOrEmpty(name) && name.Length >= 2 &&
                         !name.Any(char.IsDigit);

            if (!isNameValid && !string.IsNullOrEmpty(name))
            {
                namebox.BackColor = Color.LightPink;
            }
            else
            {
                namebox.BackColor = SystemColors.Window;
            }
            ValidateRegistrationButton();
        }

        private void agebox_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(agebox.Text, out int age))
            {
                isAgeValid = age >= 18 && age <= 120;
                agebox.BackColor = isAgeValid ? SystemColors.Window : Color.LightPink;
            }
            else
            {
                isAgeValid = false;
                agebox.BackColor = Color.LightPink;
            }
            ValidateRegistrationButton();
        }

        private void Birthday_ValueChanged(object sender, EventArgs e)
        {
            // Calculate age based on birthday
            int age = DateTime.Today.Year - Birthday.Value.Year;
            if (Birthday.Value.Date > DateTime.Today.AddYears(-age))
                age--;

            // Update age textbox
            agebox.Text = age.ToString();
        }

        private void genderMale_CheckedChanged(object sender, EventArgs e)
        {
            if (genderMale.Checked)
            {
                genderFemale.Checked = false;
                genderLGBTQ.Checked = false;
            }
        }

        private void genderFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (genderFemale.Checked)
            {
                genderMale.Checked = false;
                genderLGBTQ.Checked = false;
            }
        }

        private void genderLGBTQ_CheckedChanged(object sender, EventArgs e)
        {
            if (genderLGBTQ.Checked)
            {
                genderMale.Checked = false;
                genderFemale.Checked = false;
            }
        }

        private void phonenumber_TextChanged(object sender, EventArgs e)
        {
            string phonePattern = @"^\d{10}$"; // Assumes 10-digit phone number
            isPhoneValid = Regex.IsMatch(phonenumber.Text, phonePattern);

            phonenumber.BackColor = isPhoneValid ? SystemColors.Window : Color.LightPink;
            ValidateRegistrationButton();
        }

        private void address_TextChanged(object sender, EventArgs e)
        {
            isAddressValid = !string.IsNullOrEmpty(address.Text) && address.Text.Length >= 5;
            address.BackColor = isAddressValid ? SystemColors.Window : Color.LightPink;
            ValidateRegistrationButton();
        }

        private void ValidateRegistrationButton()
        {
            // Enable register button only if all validations pass
            Registerbtn.Enabled = isNameValid && isAgeValid && isPhoneValid && isAddressValid;
        }

        private void Registerbtn_Click(object sender, EventArgs e)
        {
            // Gather all the registration information
            string userType = registerAs.SelectedItem.ToString();
            string name = namebox.Text.Trim();
            int age = int.Parse(agebox.Text);
            DateTime birthday = Birthday.Value;
            string gender = genderMale.Checked ? "Male" :
                          (genderFemale.Checked ? "Female" : "LGBTQ");
            string phone = phonenumber.Text;
            string userAddress = address.Text;

            // Here you would typically:
            // 1. Create a user object
            // 2. Save to database
            // 3. Show success message
            MessageBox.Show("Registration successful!", "Success",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Redirect to HomePage
            Homepage homePage = new Homepage();
            homePage.Show();
            this.Hide();
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }
    }
}