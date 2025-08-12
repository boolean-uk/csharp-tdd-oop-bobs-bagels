using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercise.main.Products
{
    public class Bagel : IProduct
    {
        private string _SKU;
        private string _name;
        private string _variant;
        private double _price;


        public Bagel(string SKU)
        {
            _SKU = SKU;
            _name = "Bagel";

            InventoryDictionary inventoryDictionary = new InventoryDictionary();
            (string, double) result = inventoryDictionary.SKU_Info(SKU);

            _variant = result.Item1;
            _price = result.Item2;
        }

        public List<IProduct> MyBagel { get; set; } = new List<IProduct>();

        public string SKU => _SKU;
        public string Name => _name;
        public string Variant => _variant;
        public double Price => _price + MyBagel.Sum(x => x.Price);

        public bool AddFilling(IProduct product)
        {
            InventoryDictionary inventoryDictionary = new InventoryDictionary();

            if ((inventoryDictionary.SKU_Info(product.SKU).Item1 == ""))
            {
                Console.WriteLine("Item not in inventory");
                return false;
            }

            MyBagel.Add(product);
            return true;
        }
    }
}
