
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PharmacyManagement;
namespace PharmacyManagement
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        private void Login_Load(object sender, EventArgs e)
        {
             // Default to Customer
        }
        private void choose_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Clear fields when role changes
            username.Clear();
            password.Clear();
            ValidateLoginButton();
        }
        private void username_TextChanged(object sender, EventArgs e)
        {
            ValidateLoginButton();
        }
        private void password_TextChanged(object sender, EventArgs e)
        {
            password.PasswordChar = '*';
            ValidateLoginButton();
        }
        private void ValidateLoginButton()
        {
            // Enable login button only if all fields are filled
            loginbtn.Enabled = !string.IsNullOrEmpty(choose.Text) &&
                             !string.IsNullOrEmpty(username.Text) &&
                             !string.IsNullOrEmpty(password.Text);
        }
        private void loginbtn_Click(object sender, EventArgs e)
        {
            string userRole = choose.SelectedItem?.ToString();
            string usernameInput = username.Text;
            string passwordInput = password.Text;
            if (string.IsNullOrEmpty(userRole) || string.IsNullOrEmpty(usernameInput) || string.IsNullOrEmpty(passwordInput))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            bool loginSuccessful = false;

            if (userRole == "Customer")
            {
                if (usernameInput == "Customer1" && passwordInput == "password123")  // Example account
                {
                    loginSuccessful = true;
                }
            }
            else if (userRole == "Pharmacist")
            {
                if (usernameInput == "pharmacist1" && passwordInput == "password456")  // Example account
                {
                    loginSuccessful = true;
                }
            }

            if (loginSuccessful)
            {
                // Redirect to different forms based on role
                if (userRole == "Customer")
                {
                    MessageBox.Show("Customer login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Redirect to customer dashboard or homepage
                    Homepage customerDashboard = new Homepage();
                    customerDashboard.Show();
                    this.Hide();
                }
                else if (userRole == "Pharmacist")
                {
                    MessageBox.Show("Pharmacist login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Redirect to pharmacist dashboard
                    PharmacistDashboard pharmacistDashboard = new PharmacistDashboard();
                    pharmacistDashboard.Show();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }// Here you would normally validate against a database
             // For now, we'll just check the role and redirect

        }
        private void registerBtn_Click(object sender, EventArgs e)
        {
            Register registerForm = new Register();
            registerForm.Show();
            this.Hide();
        }
    }
}

