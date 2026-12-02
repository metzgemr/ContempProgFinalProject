using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryMaintenance
{
    public class InvItem : IDisplayable
    {
        // Mary Metzger
        public InvItem() { }

        // Mary Metzger
        public InvItem(int itemNo, string description, decimal price)
        {
            ItemNo = itemNo;
            Description = description;
            Price = price;
        }

        public int ItemNo { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        // Mary Metzger
        public virtual string GetDisplayText() => $"{ItemNo}    {Description} ({Price:c})";
    }
}