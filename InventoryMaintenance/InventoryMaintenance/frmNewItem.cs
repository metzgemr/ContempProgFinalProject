using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InventoryMaintenance
{
    public partial class frmNewItem : Form
    {
        // Mary Metzger
        public frmNewItem()
        {
            InitializeComponent();
        }

        private InvItem invItem = null;

        // Mary Metzger
        public InvItem GetNewItem()
        {
            LoadComboBox();
            this.ShowDialog();
            return invItem;
        }

        // Mary Metzger
        private void LoadComboBox()
        {
            cboSizeOrManufacturer.Items.Clear();
            if (rdoPlant.Checked)
            {
                cboSizeOrManufacturer.Items.Add("1-gallon");
                cboSizeOrManufacturer.Items.Add("5-gallon");
                cboSizeOrManufacturer.Items.Add("15-gallon");
                cboSizeOrManufacturer.Items.Add("24-inch box");
                cboSizeOrManufacturer.Items.Add("36-inch box");
            }
            else
            {
                cboSizeOrManufacturer.Items.Add("Bayer");
                cboSizeOrManufacturer.Items.Add("Jobe's");
                cboSizeOrManufacturer.Items.Add("Ortho");
                cboSizeOrManufacturer.Items.Add("Roundup");
                cboSizeOrManufacturer.Items.Add("Scotts");
            }
            cboSizeOrManufacturer.SelectedIndex = 0;
        }

        // Mary Metzger
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                int itemNo = Convert.ToInt32(txtItemNo.Text);
                string description = txtDescription.Text;
                decimal price = Convert.ToDecimal(txtPrice.Text);
                string detail = cboSizeOrManufacturer.SelectedItem?.ToString() ?? "";

                if (rdoPlant.Checked)
                {
                    invItem = new Plant(itemNo, description, price, detail);
                }
                else
                {
                    invItem = new Supply(itemNo, description, price, detail);
                }

                this.Close();
            }
        }

        // Mary Metzger
        private bool IsValidData()
        {
            return Validator.IsPresent(txtItemNo) &&
                   Validator.IsInt32(txtItemNo) &&
                   Validator.IsPresent(txtDescription) &&
                   Validator.IsPresent(txtPrice) &&
                   Validator.IsDecimal(txtPrice);
        }

        // Mary Metzger
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Mary Metzger
        private void rdoPlant_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoPlant.Checked)
            {
                lblSizeOrManufacturer.Text = "Size:";
            }
            else
            {
                lblSizeOrManufacturer.Text = "Manufacturer:";
            }
            LoadComboBox();
        }
    }
}