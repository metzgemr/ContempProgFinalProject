using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryMaintenance
{
    public class Supply : InvItem
    {
        // Mary Metzger
        public Supply() { }

        // Mary Metzger
        public Supply(int itemNo, string description, decimal price, string manufacturer)
            : base(itemNo, description, price)
        {
            Manufacturer = manufacturer;
        }

        public string Manufacturer { get; set; }

        // Mary Metzger
        public override string GetDisplayText() => $"{ItemNo}    {Manufacturer} {Description} ({Price:c})";
    }
}