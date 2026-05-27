using System.Diagnostics.Eventing.Reader;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace SecC1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtCode.Text == "" || txtMake.Text == "" || txtQuantity.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            
            lblOutput.Text = "Record added";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtCode.Text == "")
            {
                lblOutput.Text = "Record Found";
                return;
            }
            else if (txtCode.Text != txtCode.Text)
            {
                lblOutput.Text = "Record Not Found";
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (txtCode.Text == "")
            {
                lblOutput.Text = "Record Found";
                return;
            }
            else if (txtCode.Text == txtCode.Text)
            {
                lblOutput.Text = "Record deleted";
            }
            else if (txtCode.Text == "")
            {
                lblOutput.Text = "Record Not Found";
            }
        }
    }
}
