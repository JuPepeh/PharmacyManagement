using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyManagement
{
    public partial class Transaction : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=LAPTOP-TGTUSV31\\SQLEXPRESS;Initial Catalog=Pharmacistdb;Integrated Security=True;Encrypt=False;");
        //public static List<MedicineOrder> GlobalMedicineOrders = new List<MedicineOrder>();

        //private bool isMedicineValid = false;
        //private bool isMgValid = false;
        // private bool isQuantityValid = false;

        private readonly GroupBox prescriptionGroupBox;
        private readonly GroupBox qualityGroupBox;

        public class MedicineOrder
        {
            public string MedicineName { get; set; }
            public double Mg { get; set; }
            public int Quantity { get; set; }
            public bool IsGeneric { get; set; }
            public bool RequiresPrescription { get; set; }
            public decimal Price { get; set; }

            public override string ToString()
            {
                return $"{MedicineName} {Mg}mg x{Quantity} ({(IsGeneric ? "Generic" : "Branded")})";
            }
        }

        public Transaction()
        {
            InitializeComponent();

            prescriptionGroupBox = new GroupBox();
            qualityGroupBox = new GroupBox();

            SetupRadioGroups();
            SetupInitialControls();
        }

        private void SetupRadioGroups()
        {
            // Setup Prescription GroupBox
            prescriptionGroupBox.Text = "Prescription Required?";
            prescriptionGroupBox.Location = new Point(12, 150);
            prescriptionGroupBox.Size = new Size(300, 50);
            prescriptionGroupBox.Padding = new Padding(10);

            // Adjust radio button positions within prescription GroupBox
            YesPrescription.Location = new Point(20, 20);
            NoPrescription.Location = new Point(150, 20);
            prescriptionGroupBox.Controls.AddRange(new Control[] { YesPrescription, NoPrescription });

            // Setup Quality GroupBox
            qualityGroupBox.Text = "Medicine Type";
            qualityGroupBox.Location = new Point(12, 250);
            qualityGroupBox.Size = new Size(300, 50);
            qualityGroupBox.Padding = new Padding(10);

            // Adjust radio button positions within quality GroupBox
            generic.Location = new Point(20, 20);
            branded.Location = new Point(150, 20);
            qualityGroupBox.Controls.AddRange(new Control[] { generic, branded });

            Controls.AddRange(new Control[] { prescriptionGroupBox, qualityGroupBox });
            prescriptionGroupBox.BringToFront();
            qualityGroupBox.BringToFront();
        }

        private void SetupInitialControls()
        {
            // Set default states
            NoPrescription.Checked = true;
            generic.Checked = true;

            // Initialize button states
            UpdateButtonStates();

            // Set TextBox properties
            InputMedicine.MaxLength = 50;
            Mg.MaxLength = 10;
            quantityTextBox.MaxLength = 5;

            // Clear any existing orders
            //GlobalMedicineOrders.Clear();
        }

        private void UpdateButtonStates()
        {
            //bool isValid = isMedicineValid && isMgValid && isQuantityValid;
            //AddAnotherMedicine.Enabled = isValid;
            //checkoutbtn.Enabled = isValid || GlobalMedicineOrders.Any();
        }

        // Event handlers required by Designer.cs
        private void YesPrescription_CheckedChanged(object sender, EventArgs e)
        {
            if (YesPrescription.Checked)
            {
                MessageBox.Show("Please ensure you have a valid prescription ready to upload at checkout.",
                    "Prescription Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            UpdateButtonStates();
        }

        private void NoPrescription_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void generic_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void branded_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void InputMedicine_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void Mg_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void quantity_TextChanged(object sender, EventArgs e)
        {
            
        }

        public void AddMedicineToOrder(string medicine, string mg, string quality)
        {
         
        }



        private void checkoutbtn_Click(object sender, EventArgs e)
        {
            CheckOut checkoutForm = new CheckOut();
            checkoutForm.Show();
            this.Hide();
            //if (GlobalMedicineOrders.Any())
            //{
            //  Add current medicine if valid
            // if (ValidateInputs())
            //{
            //  GlobalMedicineOrders.Add(CreateMedicineOrder());
            //}

            // Navigate to checkout form
            // this.Hide();
            //CheckOut checkOutForm = new CheckOut();
            // checkOutForm.Show();
            //}
        }

        //private bool ValidateInputs()
        //{
            //if (!isMedicineValid || !isMgValid || !isQuantityValid)
           // {
           //     MessageBox.Show("Please fill in all fields correctly.", "Validation Error",
            //        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return false;
           // }

           // if (YesPrescription.Checked)
           // {
            //    var result = MessageBox.Show(
            //        "This medicine requires a prescription. Continue?",
              //      "Prescription Required",
              //      MessageBoxButtons.YesNo,
              //      MessageBoxIcon.Question);

              //  return result == DialogResult.Yes;
           // }

          //  return true;
        //}

       

        private void ClearInputFields(bool maintainPrescription = false)
        {
            InputMedicine.Clear();
            Mg.Clear();
            quantityTextBox.Clear();

            if (!maintainPrescription)
            {
                NoPrescription.Checked = true;
            }

            generic.Checked = true;

           // isMedicineValid = false;
            //isMgValid = false;
            //isQuantityValid = false;
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
           // if (GlobalMedicineOrders.Any())
            //{
                var result = MessageBox.Show(
                    "Are you sure you want to go back? Your cart will be cleared.",
                    "Confirm Navigation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                {
                    return;
                }
            //}

           //GlobalMedicineOrders.Clear();
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            prescriptionGroupBox?.Dispose();
            qualityGroupBox?.Dispose();
        }

        private void Transaction_Load(object sender, EventArgs e)
        {

        }

        private void AddAnotherMedicine_Click(object sender, EventArgs e)
        {
            try
            {
                string medicineName = InputMedicine.Text.Trim();
                string mg = Mg.Text.Trim();
                int quantity;

                if (string.IsNullOrEmpty(medicineName) || string.IsNullOrEmpty(mg) || !int.TryParse(quantityTextBox.Text, out quantity) || quantity <= 0)
                {
                    MessageBox.Show("Please enter valid details.");
                    return;
                }

                string quality = generic.Checked ? "Generic" : "Branded";

                // Check if the medicine exists in ReceiveListTable
                string query = "SELECT Price FROM ReceivingListTable WHERE ProductName = @medicine";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@medicine", medicineName);

                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (conn.State == ConnectionState.Open)
                        conn.Close();

                    if (result == null)
                    {
                        MessageBox.Show("Out of stock.");
                        return;
                    }

                    decimal price = Convert.ToDecimal(result);
                    decimal totalPrice = price * quantity;

                    // Insert data into Order_Table
                    string insertQuery = "INSERT INTO Order_Table (Medicine, Mg, Quality, Quantity) VALUES (@medicine, @mg, @quality, @quantity)";

                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@medicine", medicineName);
                        insertCmd.Parameters.AddWithValue("@mg", mg);
                        insertCmd.Parameters.AddWithValue("@quality", quality);
                        insertCmd.Parameters.AddWithValue("@quantity", quantity);


                        if (conn.State == ConnectionState.Closed)
                            conn.Open();

                        insertCmd.ExecuteNonQuery();

                        if (conn.State == ConnectionState.Open)
                            conn.Close();

                        MessageBox.Show("Medicine Added!");
                    }
                }

                // Clear fields after adding
                InputMedicine.Clear();
                Mg.Clear();
                quantityTextBox.Clear();
                generic.Checked = false;
                branded.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


    }
    
}