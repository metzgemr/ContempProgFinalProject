using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryMaintenance
{
    public partial class frmInvMaint : Form
    {
        // Mary Metzger
        public frmInvMaint()
        {
            InitializeComponent();
            this.Text = "Mary Metzger's Inventory Maintenance Application";
        }

        private List<InvItem> invItems = null;

        // Mary Metzger
        private void frmInvMaint_Load(object sender, EventArgs e)
        {
            invItems = InvItemDB.GetItems();
            LoadComboBox();
            FillItemListBox();
        }

        // Mary Metzger
        private void LoadComboBox()
        {
            cboFilterBy.DataSource = new string[] {
                "All", "Under $10", "$10 to $50", "Over $50"
            };
        }

        // Mary Metzger
        private void FillItemListBox()
        {
            lstItems.Items.Clear();

            string filter = cboFilterBy.SelectedValue?.ToString() ?? "All";
            IEnumerable<InvItem> filteredItems = null;

            if (filter == "Under $10")
            {
                filteredItems = invItems.Where(i => i.Price < 10m)
                                        .OrderBy(i => i.Description);
            }
            else if (filter == "$10 to $50")
            {
                filteredItems = invItems.Where(i => i.Price >= 10m && i.Price <= 50m)
                                        .OrderBy(i => i.Description);
            }
            else if (filter == "Over $50")
            {
                filteredItems = invItems.Where(i => i.Price > 50m)
                                        .OrderBy(i => i.Description);
            }
            else
            {
                filteredItems = invItems.OrderBy(i => i.Description);
            }

            foreach (InvItem item in filteredItems)
            {
                lstItems.Items.Add(item.DisplayText);
            }
        }

        // Mary Metzger
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmNewItem newItemForm = new frmNewItem();
            InvItem invItem = newItemForm.GetNewItem();
            if (invItem != null)
            {
                invItems.Add(invItem);
                InvItemDB.SaveItems(invItems);
                FillItemListBox();
            }
        }

        // Mary Metzger
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int i = lstItems.SelectedIndex;
            if (i != -1)
            {
                string displayText = lstItems.Items[i].ToString();

                InvItem invItem = invItems.FirstOrDefault(item => item.DisplayText == displayText);

                if (invItem != null)
                {
                    string message = $"Are you sure you want to delete {invItem.Description}?";
                    DialogResult button =
                        MessageBox.Show(message, "Confirm Delete",
                        MessageBoxButtons.YesNo);
                    if (button == DialogResult.Yes)
                    {
                        invItems.Remove(invItem);
                        InvItemDB.SaveItems(invItems);
                        FillItemListBox();
                    }
                }
            }
        }

        // Mary Metzger
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Mary Metzger
        private void cboFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillItemListBox();
        }
    }
}