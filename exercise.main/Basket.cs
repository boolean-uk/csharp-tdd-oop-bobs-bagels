using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercise.main
{
    public class Basket
    {
        private int _basketCapacity = 3;

        public List<IProduct> MyBasket { get; set; } = new List<IProduct>();

        public Dictionary<string, List<IProduct>> MyGroupedBasket => MyBasket.GroupBy(p => p.SKU).OrderBy(g => g.Key).ToDictionary(g => g.Key, g => g.ToList());

        public double TotalCost
        { 
            get 
            {
                double totalCost = 0;

                foreach (var group in MyGroupedBasket)
                {
                    totalCost += GroupCost(group);
                }

                return totalCost;
            } 
        }

        private double GroupCost(KeyValuePair<string, List<IProduct>> group)
        {
            {
                double groupCost = 0;

                int quantity = group.Value.Count();

                if (quantity >= 6 && group.Value.First().Name == "Bagel")
                {
                    int numOf12Deals = quantity / 12;
                    groupCost += (numOf12Deals * 3.99);

                    quantity -= numOf12Deals * 12;
                    int numOf6Deals = quantity / 6;
                    groupCost += (numOf6Deals * 2.49);

                    quantity -= numOf6Deals * 6;
                }

                groupCost += (quantity * group.Value.First().Price);

                return groupCost;
            }
        }

        public bool AddProduct(IProduct product)
        {
            InventoryDictionary inventoryDictionary = new InventoryDictionary();

            if ((inventoryDictionary.SKU_Info(product.SKU).Item1 == ""))
            {
                Console.WriteLine("Item not in inventory");
                return false;
            }

            if (MyBasket.Count < _basketCapacity)
            {
                MyBasket.Add(product);
                return true;
            }
            else
            {
                Console.WriteLine("Basket is full");
                return false;
            }
        }

        public bool RemoveProduct(IProduct product)
        {
            if (MyBasket.Contains(product))
            {
                MyBasket.Remove(product);
                return true;
            }
            else
            {
                Console.WriteLine("Product not found");
                return false;
            }
        }

        public void ChangeBasketCapacity(int newCapacity)
        {
            _basketCapacity = newCapacity;
        }

        public bool PrintReceipt()
        {
            if (MyBasket.Count == 0)
            {
                Console.WriteLine("No items in the basket, could not print receipt");
                return false;
            }
            else
            {
                Console.WriteLine("          ~~~ Bob's Bagels ~~~     ");
                Console.WriteLine(" ");
                Console.WriteLine($"          {DateTime.Now.Year:D4}-{DateTime.Now.Month:D2}-{DateTime.Now.Day:D2}  {DateTime.Now.Hour:D2}:{DateTime.Now.Minute:D2}:{DateTime.Now.Second:D2}     ");
                Console.WriteLine(" ");
                Console.WriteLine(" -------------------------------------- ");
                Console.WriteLine(" ");

                foreach (var group in MyGroupedBasket)
                {
                    var product = group.Value.First();
                    var quantity = group.Value.Count();
                    string col1 = $" {product.Variant} {product.Name}";
                    string col2 = $"{quantity}";

                    var groupCost = GroupCost(group);
                    string col3 = $"£{(groupCost):0.00}";
                    //string col3 = $"£{(product.Price * quantity):0.00}";

                    Console.WriteLine("{0,-27} {1,-5} {2,-15}", col1, col2, col3);
                }

                Console.WriteLine(" ");
                Console.WriteLine(" -------------------------------------- ");

                string totalCost = $"£{TotalCost:0.00}";
                if (TotalCost >= 10.0)
                {
                    Console.WriteLine("{0,-31} {1,0} {2,-15}", " Total", "", totalCost);
                }
                else
                {
                    Console.WriteLine("{0,-32} {1,0} {2,-15}", " Total", "", totalCost);
                }

                Console.WriteLine(" ");  
                Console.WriteLine("                Thank you       ");
                Console.WriteLine("             for your order!       ");

                return true;
            }
        }
    }
}
 