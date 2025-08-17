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
    public partial class CustomerSales : Form
    {
        SqlConnection conn = new SqlConnection("Data Source=LAPTOP-TGTUSV31\\SQLEXPRESS;Initial Catalog=Pharmacistdb;Integrated Security=True;Encrypt=False;");


        private void LoadOrders()
        {
            string query = "SELECT * FROM Order_Table";
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        public CustomerSales()
        {
            InitializeComponent();
       
        }
        
        private void back_Click(object sender, EventArgs e)
        {
            this.Hide();
            PharmacistDashboard dashboard = new PharmacistDashboard();
            dashboard.Show();
        }

        private void CustomerSales_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }
    }
}
