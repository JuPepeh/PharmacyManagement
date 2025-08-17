using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyManagement
{
    public partial class PharmacistDashboard : Form
    {
        public PharmacistDashboard()
        {
            InitializeComponent();
        }

        private void CosSalesBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            CustomerSales customerSalesForm = new CustomerSales();
            this.Hide(); // Hide dashboard
            customerSalesForm.ShowDialog(); // Open form as modal
            this.Show(); // Show dashboard again after closing
        }

        private void InvBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            InventorySales inventorySalesForm = new InventorySales();
            inventorySalesForm.ShowDialog();
            this.Show();
        }

        private void RecListBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            ReceivingLists receivingListsForm = new ReceivingLists();
            receivingListsForm.Show();
             // Hides the dashboard
        }

        private void PharmacistDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}

