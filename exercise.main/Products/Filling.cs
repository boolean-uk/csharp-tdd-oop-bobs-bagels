using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercise.main.Products
{
    public class Filling : IProduct
    {

        private string _SKU;
        private string _name;
        private string _variant;
        private double _price;

        public Filling(string SKU)
        {
            _SKU = SKU;
            _name = "Filling";

            InventoryDictionary inventoryDictionary = new InventoryDictionary();
            (string, double) result = inventoryDictionary.SKU_Info(SKU);

            _variant = result.Item1;
            _price = result.Item2;
        }

        public string SKU => _SKU;
        public string Name => _name;
        public string Variant => _variant;
        public double Price => _price;
    }
}
