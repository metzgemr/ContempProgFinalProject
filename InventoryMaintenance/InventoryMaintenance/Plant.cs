using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryMaintenance
{
    // The Plant class signifies inheritance because it inherits properties and methods from the InvItem class due to the following statement containing ": InvItem"

    public class Plant : InvItem
    {
        // Mary Metzger
        public Plant() { }

        // Mary Metzger
        public Plant(int itemNo, string description, decimal price, string size)
            : base(itemNo, description, price)
        {
            Size = size;
        }

        public string Size { get; set; }

        // Mary Metzger
        public override string GetDisplayText() => $"{ItemNo}    {Size} {Description} ({Price:c})";
    }
}