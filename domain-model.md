# Domain models

## Core requirements

1. As a member of the public, So I can order a bagel before work, I'd like to add a specific type of bagel to my basket.

| Classes   | Methods/Properties           | Scenario                             | Outputs |
|-----------|------------------------------|--------------------------------------|---------|
| Basket.cs | AddProduct(IProduct product) | Add bagel to List<IProduct> MyBasket | bool    |


2. As a member of the public, So I can change my order, I'd like to remove a bagel from my basket.

| Classes   | Methods/Properties              | Scenario                                  | Outputs |
|-----------|---------------------------------|-------------------------------------------|---------|
| Basket.cs | RemoveProduct(IProduct product) | Remove bagel from List<IProduct> MyBasket | bool    |


3. As a member of the public, So that I can not overfill my small bagel basket, I'd like to know when my basket is full when I try adding an item beyond my basket capacity.

| Classes   | Methods/Properties               | Scenario                       | Outputs |
|-----------|----------------------------------|--------------------------------|---------|
| Basket.cs | private int _basketCapacity = 3; | Sets _basketCapacity to 3      | bool    |
| Basket.cs | AddProduct(IProduct product)     | If basket is full return false | bool    |


4. As a Bob's Bagels manager, So that I can expand my business, I’d like to change the capacity of baskets.

| Classes   | Methods/Properties                    | Scenario                            | Outputs |
|-----------|---------------------------------------|-------------------------------------|---------|
| Basket.cs | ChangeBasketCapacity(int newCapacity) | Sets _basketCapacity to newCapacity | bool    |


5. As a member of the public, So that I can maintain my sanity, I'd like to know if I try to remove an item that doesn't exist in my basket.

| Classes   | Methods/Properties              | Scenario                          | Outputs |
|-----------|---------------------------------|-----------------------------------|---------|
| Basket.cs | RemoveProduct(IProduct product) | If product not found return false | bool    |


6. As a customer, So I know how much money I need, I'd like to know the total cost of items in my basket.

| Classes   | Methods/Properties                                                      | Scenario                                    | Outputs |
|-----------|-------------------------------------------------------------------------|---------------------------------------------|---------|
| Basket.cs | public double TotalCost { get { return MyBasket.Sum(x => x.Price);  } } | Sums the prices of the products in Mybasket | double  |


7. As a customer, So I know what the damage will be, I'd like to know the cost of a bagel before I add it to my basket.

| Classes  | Methods/Properties             | Scenario                                             | Outputs |
|----------|--------------------------------|------------------------------------------------------|---------|
| Bagel.cs | public double Price => _price; | Gets the price of the bagel before added to MyBasket | double  |


8. As a customer, So I can shake things up a bit, I'd like to be able to choose fillings for my bagel.

| Classes  | Methods/Properties           | Scenario                | Outputs |
|----------|------------------------------|-------------------------|---------|
| Bagel.cs | AddFilling(IProduct product) | Adds filling to MyBagel | bool    |


9. As a customer, So I don't over-spend, I'd like to know the cost of each filling before I add it to my bagel order.

| Classes    | Methods/Properties             | Scenario                                                          | Outputs |
|------------|--------------------------------|-------------------------------------------------------------------|---------|
| Filling.cs | public double Price => _price; | Gets the price of the filling before added to MyBasket or Mybagel | double  |


10. As the manager,So we don't get any weird requests, I want customers to only be able to order things that we stock in our inventory.

| Classes   | Methods/Properties           | Scenario                         | Outputs |
|-----------|------------------------------|----------------------------------|---------|
| Basket.cs | AddProduct(IProduct product) | If not in inventory return false | bool    |



## Extension 1: Discounts

Our goods are priced individually. In addition, some items are multi-priced: buy n of them, and they'll cost you y pounds.
Every Bagel is available for the 6 for 2.49 and 12 for 3.99 offer, but fillings still cost the extra amount per bagel.
Update and extend your program to handle these orders at Bob's Bagels.

| Classes   | Methods/Properties                                                   | Scenario                                                    | Outputs |
|-----------|----------------------------------------------------------------------|-------------------------------------------------------------|---------|
| Basket.cs | private double GroupCost(KeyValuePair<string, List<IProduct>> group) | Calculate the cost for each variant with the bagel discount | double  |



## Extension 2: Receipts

Update and extend your program to handle printing receipts. These receipts should print to the terminal.

| Classes     | Methods/Properties | Scenario                           | Outputs |
|-------------|--------------------|------------------------------------|---------|
| Receipts.cs | PrintReceipt()     | Prints the recipts to the terminal | bool    |