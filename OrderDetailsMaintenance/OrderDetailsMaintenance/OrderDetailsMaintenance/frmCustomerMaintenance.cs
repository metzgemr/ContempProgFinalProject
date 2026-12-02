using System;
using System.Linq;
using System.Windows.Forms;

namespace OrderDetailsMaintenance
{
    public partial class frmCustomerMaintenance : Form
    {
        // Mary Metzger
        public frmCustomerMaintenance()
        {
            InitializeComponent();
            this.Text = "Mary Metzger's Order Details Application";
        }

        // Mary Metzger
        private void btnFind_Click(object sender, EventArgs e)
        {
            string customerId = txtCustomerId.Text.Trim();

            if (string.IsNullOrEmpty(customerId))
            {
                MessageBox.Show("Please enter a Customer ID.", "Input Error");
                return;
            }

            using (var context = new NorthwindContext())
            {
                var customer = context.Customers.Find(customerId);

                if (customer != null)
                {
                    txtContact.Text = customer.ContactName;
                    txtAddress.Text = customer.Address;
                    txtCity.Text = customer.City;
                    txtCountry.Text = customer.Country;
                }
                else
                {
                    MessageBox.Show("No customer found with that ID.", "Not Found");
                    ClearTextboxes();
                }
            }
        }

        // Mary Metzger
        private void btnSave_Click(object sender, EventArgs e)
        {
            string customerId = txtCustomerId.Text.Trim();

            if (string.IsNullOrEmpty(customerId))
            {
                MessageBox.Show("Please find a customer first.", "Validation Error");
                return;
            }

            using (var context = new NorthwindContext())
            {
                var customer = context.Customers.Find(customerId);

                if (customer != null)
                {
                    customer.ContactName = txtContact.Text;
                    customer.Address = txtAddress.Text;
                    customer.City = txtCity.Text;
                    customer.Country = txtCountry.Text;

                    context.Customers.Update(customer);
                    context.SaveChanges();

                    MessageBox.Show("Customer updated successfully.", "Save Successful");
                }
            }
        }

        // Mary Metzger
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Mary Metzger
        private void ClearTextboxes()
        {
            txtContact.Clear();
            txtAddress.Clear();
            txtCity.Clear();
            txtCountry.Clear();
        }
    }
}