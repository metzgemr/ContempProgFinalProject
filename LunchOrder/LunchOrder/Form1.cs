using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LunchOrder
{
    public partial class Form1 : Form
    {
        private const decimal HamburgerPrice = 6.95m;
        private const decimal HamburgerAddOnPrice = 0.75m;

        private const decimal PizzaPrice = 5.95m;
        private const decimal PizzaAddOnPrice = 0.50m;

        private const decimal SaladPrice = 4.95m;
        private const decimal SaladAddOnPrice = 0.25m;

        private const decimal TaxRate = 0.0775m;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Mary Metzger's Lunch Order Application";
        }

        //Mary Metzger
        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            decimal subtotal = 0.0m;
            decimal addOnPrice = 0.0m;

            if (rdoHamburger.Checked)
            {
                subtotal += HamburgerPrice;
                addOnPrice = HamburgerAddOnPrice;
            }
            else if (rdoPizza.Checked)
            {
                subtotal += PizzaPrice;
                addOnPrice = PizzaAddOnPrice;
            }
            else if (rdoSalad.Checked)
            {
                subtotal += SaladPrice;
                addOnPrice = SaladAddOnPrice;
            }

            int addOnCount = 0;
            if (chkAddOn1.Checked) addOnCount++;
            if (chkAddOn2.Checked) addOnCount++;
            if (chkAddOn3.Checked) addOnCount++;

            subtotal += (addOnCount * addOnPrice);

            decimal salesTax = subtotal * TaxRate;
            decimal orderTotal = subtotal + salesTax;

            txtSubtotal.Text = subtotal.ToString("c");
            txtSalesTax.Text = salesTax.ToString("c");
            txtOrderTotal.Text = orderTotal.ToString("c");
        }

        //Mary Metzger
        private void MainCourse_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoHamburger.Checked)
            {
                gbxAddOns.Text = "Add-on items ($.75 / each)";
                chkAddOn1.Text = "Lettuce, tomato, and onions";
                chkAddOn2.Text = "Mayonnaise and mustard";
                chkAddOn3.Text = "French fries";
            }
            else if (rdoPizza.Checked)
            {
                gbxAddOns.Text = "Add-on items ($.50 / each)";
                chkAddOn1.Text = "Pepperoni";
                chkAddOn2.Text = "Sausage";
                chkAddOn3.Text = "Olives";
            }
            else if (rdoSalad.Checked)
            {
                gbxAddOns.Text = "Add-on items ($.25 / each)";
                chkAddOn1.Text = "Croutons";
                chkAddOn2.Text = "Bacon bits";
                chkAddOn3.Text = "Bread sticks";
            }

            ClearAddOns();
            ClearTotals();
        }

        //Mary Metzger
        private void AddOn_CheckedChanged(object sender, EventArgs e)
        {
            ClearTotals();
        }

        //Mary Metzger
        private void ClearTotals()
        {
            txtSubtotal.Clear();
            txtSalesTax.Clear();
            txtOrderTotal.Clear();
        }

        //Mary Metzger
        private void ClearAddOns()
        {
            chkAddOn1.Checked = false;
            chkAddOn2.Checked = false;
            chkAddOn3.Checked = false;
        }

        //Mary Metzger
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}