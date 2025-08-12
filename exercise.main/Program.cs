using exercise.main;
using exercise.main.Products;
using System.Net.Http.Headers;

Basket basket = new Basket();

Bagel onionbagel = new Bagel("BGLO");
Bagel plainbagel = new Bagel("BGLP");
Bagel everythingbagel = new Bagel("BGLE");
Coffee blackcoffee = new Coffee("COFB");

basket.ChangeBasketCapacity(23);

basket.AddProduct(onionbagel);
basket.AddProduct(onionbagel);

basket.AddProduct(plainbagel);
basket.AddProduct(plainbagel);
basket.AddProduct(plainbagel);
basket.AddProduct(plainbagel);
basket.AddProduct(plainbagel);
basket.AddProduct(plainbagel);
basket.AddProduct(plainbagel);
basket.AddProduct(plainbagel);
basket.AddProduct(plainbagel);
basket.AddProduct(plainbagel);
basket.AddProduct(plainbagel);
basket.AddProduct(plainbagel);

basket.AddProduct(everythingbagel);
basket.AddProduct(everythingbagel);
basket.AddProduct(everythingbagel);
basket.AddProduct(everythingbagel);
basket.AddProduct(everythingbagel);
basket.AddProduct(everythingbagel);

basket.AddProduct(blackcoffee);
basket.AddProduct(blackcoffee);
basket.AddProduct(blackcoffee);

basket.PrintReceipt();
