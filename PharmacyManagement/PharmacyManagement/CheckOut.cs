using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PharmacyManagement
{
    public partial class CheckOut : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=LAPTOP-TGTUSV31\\SQLEXPRESS;Initial Catalog=Pharmacistdb;Integrated Security=True;Encrypt=False;");
        
        // Replace with actual DB connection

        // private const decimal SHIPPING_FEE = 50.00m;
        // private decimal subtotalAmount = 0.00m;
        // private string selectedPaymentMethod = "";

        // Static list to store completed orders
        //public static List<Order> CompletedOrders = new List<Order>();

        public class Order
        {
           // public string CustomerName { get; set; }
           // public string Address { get; set; }
           /// public string PhoneNumber { get; set; }
           // public string PaymentMethod { get; set; }
          //  public List<Transaction.MedicineOrder> Medicines { get; set; }
          //  public decimal Subtotal { get; set; }
           // public decimal ShippingFee { get; set; }
           // public decimal TotalAmount { get; set; }
          //  public DateTime OrderDate { get; set; }
        }

        public CheckOut()
        {
            InitializeComponent();
            LoadSubtotal();

        }

        private void LoadSubtotal()
        {
            string query = "SELECT SUM(TotalPayment) FROM Order_Table";
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            object result = cmd.ExecuteScalar();
            conn.Close();

            decimal subtotal = result != DBNull.Value ? Convert.ToDecimal(result) : 0;
            subtotalTxtBox.Text = subtotal.ToString();
            shipTotal.Text = "50"; // Shipping Fee
            totalPayment.Text = (subtotal + 50).ToString();
        }
        private void InitializeCheckout()
        {
            // Calculate subtotal from GlobalMedicineOrders
            //subtotalAmount = Transaction.GlobalMedicineOrders.Sum(m => m.Price);

            // Update display fields
            //subtotal.Text = subtotalAmount.ToString("C");
            //shipTotal.Text = SHIPPING_FEE.ToString("C");
           // UpdateTotalPayment();
        }

        private void UpdateTotalPayment()
        {
           // decimal total = subtotalAmount + SHIPPING_FEE;
            //totalPayment.Text = total.ToString("C");
        }

        private void name_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void address_TextChanged(object sender, EventArgs e)
        {
        //    ValidateFields();
        }

        private void phoneNumber_TextChanged(object sender, EventArgs e)
        {
            // Only allow numbers and limit to 11 digits
           // if (System.Text.RegularExpressions.Regex.IsMatch(phoneNumberTextbox.Text, "[^0-9]"))
          //  {
          //      phoneNumberTextbox.Text = phoneNumberTextbox.Text.Remove(phoneNumberTextbox.Text.Length - 1);
           //     phoneNumberTextbox.SelectionStart = phoneNumberTextbox.Text.Length;
           // }
          //  ValidateFields();
        }

        private void paymaya_CheckedChanged(object sender, EventArgs e)
        {
           // if (paymaya.Checked)
            //{
            //    selectedPaymentMethod = "PayMaya";
            ////    ValidateFields();
           // }
        }

        private void gcash_CheckedChanged(object sender, EventArgs e)
        {
           // if (gcash.Checked)
           // {
           //     selectedPaymentMethod = "GCash";
           //     ValidateFields();
           // }
        }

        private void BackBtn_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to go back? Your current order will be maintained.",
                "Confirm Navigation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();
                var transactionForm = new Transaction();
                transactionForm.Show();
            }
        }

        private void placeOrder_Click(object sender, EventArgs e)
        {
            string name = nameTexBox.Text;
            string address = addressTextbox.Text;
            string phone = phoneNumberTextbox.Text;
            string paymentMethod = paymaya.Checked ? "PayMaya" : "GCash";
            decimal subtotal = Convert.ToDecimal(subtotalTxtBox.Text);
            decimal shipping = Convert.ToDecimal(shipTotal.Text);
            decimal total = Convert.ToDecimal(totalPayment.Text);

            string insertQuery = "UPDATE Order_Table SET Name = @name, Address = @address, PhoneNum = @phone, PaymentMethod = @paymentMethod, MerchandiseSubTotal = @subtotal, ShippingAmount = @shipping, TotalPayment = @total WHERE Name IS NULL";
            SqlCommand cmd = new SqlCommand(insertQuery, conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.Parameters.AddWithValue("@phone", phone);
            cmd.Parameters.AddWithValue("@paymentMethod", paymentMethod);
            cmd.Parameters.AddWithValue("@subtotal", subtotal);
            cmd.Parameters.AddWithValue("@shipping", shipping);
            cmd.Parameters.AddWithValue("@total", total);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Order Placed Successfully!");


            // Navigate to the next form (assuming it's called "Transaction")
            this.Hide();
            Transaction transactionForm = new Transaction();
            transactionForm.Show();
        }
        
        private void CheckOut_Load(object sender, EventArgs e)
        {

        }
    }

            //if (!ValidateFields())
            // {
            // MessageBox.Show("Please fill in all required fields correctly.",
            //    "Validation Error",
            //   MessageBoxButtons.OK,
            //  MessageBoxIcon.Warning);
            //return;
            // }

            // Create new order
            //var order = new Order
            //{
            //  CustomerName = name.Text.Trim(),
            // Address = address.Text.Trim(),
            // PhoneNumber = phoneNumberTextbox.Text.Trim(),
            // PaymentMethod = selectedPaymentMethod,
            //Medicines = new List<Transaction.MedicineOrder>(Transaction.GlobalMedicineOrders),
            // Subtotal = subtotalAmount,
            // ShippingFee = SHIPPING_FEE,
            // TotalAmount = subtotalAmount + SHIPPING_FEE,
            //  OrderDate = DateTime.Now
            // };

            // Add to completed orders
            //CompletedOrders.Add(order);

            // Clear the global medicine orders
            // Transaction.GlobalMedicineOrders.Clear();

            // MessageBox.Show($"Order placed successfully!\nTotal Amount: {order.TotalAmount:C}\nThank you for your purchase!",
            //    "Order Confirmation",
            //    MessageBoxButtons.OK,
            //  MessageBoxIcon.Information);

            // Return to main transaction form
            //  this.Hide();
            // var transactionForm = new Transaction();
            // transactionForm.Show();
        

       
    
}