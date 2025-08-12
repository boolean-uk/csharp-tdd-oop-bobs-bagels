using exercise.main;
using exercise.main.Products;
using NUnit.Framework.Interfaces;

namespace exercise.tests;

public class Tests
{
    // 1. As a member of the public, So I can order a bagel before work, I'd like to add a specific type of bagel to my basket.
    [Test]
    public void AddBagelToBasket()
    {
        // arrange
        Basket basket = new Basket();
        Bagel bagel = new Bagel("BGLO");

        // act
        basket.AddProduct(bagel);

        // assert
        Assert.IsTrue(basket.MyBasket.Count == 1);
        Assert.That(basket.MyBasket[0].SKU, Is.EqualTo("BGLO"));
    }

    // 2. As a member of the public, So I can change my order, I'd like to remove a bagel from my basket.
    [Test]
    public void RemoveBagelFromBasket()
    {
        // arrange
        Basket basket = new Basket();
        Bagel bagel1 = new Bagel("BGLO");
        Bagel bagel2 = new Bagel("BGLP");
        basket.AddProduct(bagel1);
        basket.AddProduct(bagel2);

        // act
        basket.RemoveProduct(bagel1);

        // assert
        Assert.IsTrue(basket.MyBasket.Count == 1);
        Assert.That(basket.MyBasket[0].SKU, Is.EqualTo("BGLP"));
    }

    // 3. As a member of the public, So that I can not overfill my small bagel basket, I'd like to know when my basket is full when I try adding an item beyond my basket capacity.
    [Test]
    public void IsBasketFull()
    {
        // arrange
        Basket basket = new Basket();
        Bagel bagel1 = new Bagel("BGLO");
        Bagel bagel2 = new Bagel("BGLP");
        Bagel bagel3 = new Bagel("BGLE");
        Bagel bagel4 = new Bagel("BGLS");
        basket.AddProduct(bagel1);
        basket.AddProduct(bagel2);
        basket.AddProduct(bagel3);

        // act
        var result = basket.AddProduct(bagel4);

        // assert
        Assert.IsTrue(basket.MyBasket.Count == 3);
        Assert.That(result, Is.EqualTo(false));
    }

    // 4. As a Bob's Bagels manager, So that I can expand my business, I’d like to change the capacity of baskets.
    [Test]
    public void ChangeBasketCapacity()
    {
        // arrange
        Basket basket = new Basket();
        Bagel bagel1 = new Bagel("BGLO");
        Bagel bagel2 = new Bagel("BGLP");
        Bagel bagel3 = new Bagel("BGLE");
        Bagel bagel4 = new Bagel("BGLS");
        basket.AddProduct(bagel1);
        basket.AddProduct(bagel2);
        basket.AddProduct(bagel3);

        // act
        basket.ChangeBasketCapacity(4);
        var result = basket.AddProduct(bagel4);

        // assert
        Assert.IsTrue(basket.MyBasket.Count == 4);
        Assert.That(result, Is.EqualTo(true));
    }

    // 5. As a member of the public, So that I can maintain my sanity, I'd like to know if I try to remove an item that doesn't exist in my basket.
    [Test]
    public void RemoveItemDoesNotExist()
    {
        // arrange
        Basket basket = new Basket();
        Bagel bagel1 = new Bagel("BGLO");
        Bagel bagel2 = new Bagel("BGLP");
        basket.AddProduct(bagel1);

        // act
        var result = basket.RemoveProduct(bagel2);

        // assert
        Assert.IsTrue(basket.MyBasket.Count == 1);
        Assert.That(result, Is.EqualTo(false));
    }

    // 6. As a customer, So I know how much money I need, I'd like to know the total cost of items in my basket.
    [Test]
    public void GetTotalCostofItemsInBasket()
    {
        // arrange
        Basket basket = new Basket();
        Bagel bagel1 = new Bagel("BGLO");
        Bagel bagel2 = new Bagel("BGLP");
        basket.AddProduct(bagel1);
        basket.AddProduct(bagel2);

        // act
        var result = basket.TotalCost;

        // assert
        Assert.IsTrue(basket.MyBasket.Count == 2);
        Assert.That(result, Is.EqualTo(0.88));
    }

    // 7. As a customer, So I know what the damage will be, I'd like to know the cost of a bagel before I add it to my basket.
    [Test]
    public void GetCostOfBagel()
    {
        // arrange
        Bagel bagel = new Bagel("BGLO");
        Filling filling = new Filling("FILB");
        bagel.AddFilling(filling);

        // act
        var result = bagel.Price;

        // assert
        Assert.That(result, Is.EqualTo(0.61));
    }

    // 8. As a customer, So I can shake things up a bit, I'd like to be able to choose fillings for my bagel.
    [Test]
    public void ChooseFillingForBagel()
    {
        // arrange
        Basket basket = new Basket();
        Bagel bagel1 = new Bagel("BGLO");
        basket.AddProduct(bagel1);
        Filling filling1 = new Filling("FILB");
        Filling filling2 = new Filling("FILE");
        Filling filling3 = new Filling("FILA");

        // act
        var result1 = bagel1.AddFilling(filling1);
        var result2 = bagel1.AddFilling(filling2);
        var result3 = bagel1.AddFilling(filling3);

        // assert
        Assert.IsTrue(bagel1.MyBagel.Count == 2);
        Assert.That(bagel1.MyBagel[0].SKU, Is.EqualTo("FILB"));
        Assert.That(bagel1.MyBagel[1].SKU, Is.EqualTo("FILE"));
        Assert.IsFalse(result3);
    }

    // 9. As a customer, So I don't over-spend, I'd like to know the cost of each filling before I add it to my bagel order.
    [Test]
    public void GetCostOfFilling()
    {
        // arrange
        Filling filling = new Filling("FILX");

        // act
        var result = filling.Price;

        // assert
        Assert.That(result, Is.EqualTo(0.12));
    }

    // 10. As the manager,So we don't get any weird requests, I want customers to only be able to order things that we stock in our inventory.
    [Test]
    public void OnlyProductsInInventory()
    {
        // arrange
        Basket basket = new Basket();
        Bagel bagel1 = new Bagel("BGLA");
        Bagel bagel2 = new Bagel("BGLO");
        Coffee coffee1 = new Coffee("COFA");
        Coffee coffee2 = new Coffee("COFB");

        // act
        var result1 = basket.AddProduct(bagel1);
        basket.AddProduct(bagel2);
        var result2 = basket.AddProduct(coffee1);
        basket.AddProduct(coffee2);

        // assert
        Assert.That(result1, Is.EqualTo(false));
        Assert.That(basket.MyBasket[0].SKU, Is.EqualTo("BGLO"));
        Assert.That(result2, Is.EqualTo(false));
        Assert.That(basket.MyBasket[1].SKU, Is.EqualTo("COFB"));
    }
}
