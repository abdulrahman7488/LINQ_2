using LINQ_2;
using System.Collections.Generic;

public static class ListGenerators
{
    public static List<Product> ProductList = new List<Product>
    {
        new Product { ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18, UnitsInStock = 39 },
        new Product { ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19, UnitsInStock = 17 },
        new Product { ProductID = 3, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31, UnitsInStock = 20 },
        new Product { ProductID = 18, ProductName = "Carnarvon Tigers", Category = "Seafood", UnitPrice = 62, UnitsInStock = 42 }
    };

    public static List<Customer> CustomerList = new List<Customer>
    {
        new Customer
        {
            CompanyName = "ABC Corp",
            Country = "USA",
            Orders = new List<Order>
            {
                new Order { Total = 500 },
                new Order { Total = 300 }
            }
        },
        new Customer
        {
            CompanyName = "XYZ Ltd",
            Country = "UK",
            Orders = new List<Order>
            {
                new Order { Total = 700 }
            }
        }
    };
}