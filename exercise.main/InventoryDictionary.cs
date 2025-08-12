using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercise.main
{
    public class InventoryDictionary
    {
        Dictionary<string, (string Variant, double Price)> inventoryDictionary;
        public InventoryDictionary()
        {
            inventoryDictionary = new Dictionary<string, (string Variant, double Price)>();

            double bagelPrice = 0.49;
            inventoryDictionary.Add("BGLO", ("Onion", bagelPrice));
            inventoryDictionary.Add("BGLP", ("Plain", 0.39));
            inventoryDictionary.Add("BGLE", ("Everything", bagelPrice));
            inventoryDictionary.Add("BGLS", ("Sesame", bagelPrice));

            double fillingPrice = 0.12;
            inventoryDictionary.Add("FILB", ("Bacon", fillingPrice));
            inventoryDictionary.Add("FILE", ("Egg", fillingPrice));
            inventoryDictionary.Add("FILC", ("Cheese", fillingPrice));
            inventoryDictionary.Add("FILX", ("Cream Cheese", fillingPrice));
            inventoryDictionary.Add("FILS", ("Smoked Salmon", fillingPrice));
            inventoryDictionary.Add("FILH", ("Ham", fillingPrice));

            double coffeePrice = 1.29;
            inventoryDictionary.Add("COFB", ("Black", 0.99));
            inventoryDictionary.Add("COFW", ("White", 1.19));
            inventoryDictionary.Add("COFC", ("Capuccino", coffeePrice));
            inventoryDictionary.Add("COFL", ("Latte", coffeePrice));

            /*foreach (KeyValuePair<string, (string, double)> kvp in inventoryDictionary)
            {
                Console.WriteLine($"Key: {kvp.Key} Value: {kvp.Value}");
            }*/
        }

        public (string, double) SKU_Info(string SKU)
        {
            if (inventoryDictionary.ContainsKey(SKU))
            {
                (string, double) info;
                info = inventoryDictionary[SKU];
                return info;
            }

            return ("", 0.00);
        }
    }
}
