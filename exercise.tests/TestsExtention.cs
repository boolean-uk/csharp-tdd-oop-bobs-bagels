using exercise.main;
using exercise.main.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace exercise.tests
{
    public class TestsExtention
    {
        [Test]
        public void AddsDiscounts1()
        {
            // arrange
            Basket basket12 = new Basket();
            Bagel onionBagel = new Bagel("BGLO");

            basket12.ChangeBasketCapacity(13);

            basket12.AddProduct(onionBagel);
            basket12.AddProduct(onionBagel);
            basket12.AddProduct(onionBagel);
            basket12.AddProduct(onionBagel);
            basket12.AddProduct(onionBagel);
            basket12.AddProduct(onionBagel);
            basket12.AddProduct(onionBagel);
            basket12.AddProduct(onionBagel);
            basket12.AddProduct(onionBagel);
            basket12.AddProduct(onionBagel);
            basket12.AddProduct(onionBagel);
            basket12.AddProduct(onionBagel);
            basket12.AddProduct(onionBagel);

            Basket basket6 = new Basket();

            basket6.ChangeBasketCapacity(7);

            basket6.AddProduct(onionBagel);
            basket6.AddProduct(onionBagel);
            basket6.AddProduct(onionBagel);
            basket6.AddProduct(onionBagel);
            basket6.AddProduct(onionBagel);
            basket6.AddProduct(onionBagel);
            basket6.AddProduct(onionBagel);

            Basket basket = new Basket();

            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);

            // act
            double result12 = Math.Round(basket12.TotalCost, 2);
            double result6 = Math.Round(basket6.TotalCost, 2);
            double result = Math.Round(basket.TotalCost, 2);

            // assert
            Assert.IsTrue(basket12.MyBasket.Count == 13);
            Assert.That(result12, Is.EqualTo(4.48));
            Assert.IsTrue(basket6.MyBasket.Count == 7);
            Assert.That(result6, Is.EqualTo(2.98));
            Assert.IsTrue(basket.MyBasket.Count == 3);
            Assert.That(result, Is.EqualTo(0.49 * 3));
        }

        [Test]
        public void AddsDiscounts2()
        {
            // arrange
            Basket basket = new Basket();
            Bagel onionBagel = new Bagel("BGLO");

            basket.ChangeBasketCapacity(21);

            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);

            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);
            basket.AddProduct(onionBagel);

            basket.AddProduct(onionBagel);

            // act
            double result = Math.Round(basket.TotalCost, 2);

            // assert
            Assert.IsTrue(basket.MyBasket.Count == 19);
            Assert.That(result, Is.EqualTo(6.97));
        }

        [Test]
        public void PrintsReceipt()
        {
            // arrange
            Basket basket = new Basket();
            Basket emptyBasket = new Basket();
            Bagel onionBagel = new Bagel("BGLO");
            Bagel plainBagel = new Bagel("BGLP");
            Coffee blackCoffee = new Coffee("COFB");
            basket.AddProduct(onionBagel);
            basket.AddProduct(plainBagel);
            basket.AddProduct(blackCoffee);

            // act
            var result1 = basket.PrintReceipt();
            var result2 = emptyBasket.PrintReceipt();

            // assert
            Assert.IsTrue(basket.MyBasket.Count == 3);
            Assert.IsTrue(result1);
            Assert.IsTrue(emptyBasket.MyBasket.Count == 0);
            Assert.That(result2, Is.EqualTo(false));
        }
    }
}
