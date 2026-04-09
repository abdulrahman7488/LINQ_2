using System;
using System.Linq;

namespace LINQ_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Top 3 most expensive products
            var top3Expensive = ListGenerators.ProductList
                .OrderByDescending(p => p.UnitPrice)
                .Take(3);

            // 2. Page 2, page size = 5
            var page2 = ListGenerators.ProductList
                .Skip(5)
                .Take(5);

            // 3. Take while price < 25
            var under25 = ListGenerators.ProductList
                .OrderBy(p => p.UnitPrice)
                .TakeWhile(p => p.UnitPrice < 25);

            // 4. All seafood in stock?
            bool allSeafoodInStock = ListGenerators.ProductList
                .Where(p => p.Category == "Seafood")
                .All(p => p.UnitsInStock > 0);

            // 5. Contains 9?
            int[] ids = { 3, 9, 13, 18 };
            bool contains9 = ids.Contains(9);

            // 6. Group by category with count
            var groupedWithCount = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Count = g.Count()
                });

            // 7. Group names by category
            var groupedNames = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Products = g.Select(p => p.ProductName)
                });

            // 8. Categories with > 3 products
            var categoriesMoreThan3 = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Where(g => g.Count() > 3)
                .Select(g => g.Key);

            // 9. Query Syntax - Customers by Country
            var customersByCountry =
                from c in ListGenerators.CustomerList
                group c by c.Country into countryGroup
                select new
                {
                    Country = countryGroup.Key,
                    Count = countryGroup.Count(),
                    TotalOrderValue = countryGroup.Sum(c => c.Orders.Sum(o => o.Total))
                };

            // 10. Total units in stock
            int totalUnits = ListGenerators.ProductList
                .Sum(p => p.UnitsInStock);

            // 11. Cheapest and most expensive
            decimal cheapest = ListGenerators.ProductList
                .Min(p => p.UnitPrice);

            decimal mostExpensive = ListGenerators.ProductList
                .Max(p => p.UnitPrice);

            // 12. Distinct categories
            var distinctCategories = ListGenerators.ProductList
                .Select(p => p.Category)
                .Distinct();

            // 13. In setA but not setB
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };

            var diffIds = setA.Except(setB);

            // 14. Countries in list1 not in list2 (ignore case)
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };

            var countryDiff = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

            // 15. Dictionary by ProductID
            var productDictionary = ListGenerators.ProductList
                .ToDictionary(p => p.ProductID);

            var product18 = productDictionary.GetValueOrDefault(18);

            // 16. First product price > 50
            var firstAbove50 = ListGenerators.ProductList
                .First(p => p.UnitPrice > 50);

            // 17. First product > 500 or null
            var firstAbove500 = ListGenerators.ProductList
                .FirstOrDefault(p => p.UnitPrice > 500);

            // 18. Multiplication table row for 7
            var table7 = Enumerable.Range(1, 10)
                .Select(x => 7 * x);

            // 19. Even numbers from 1 to 30
            var evens = Enumerable.Range(1, 30)
                .Where(x => x % 2 == 0);

            // 20. Concatenate first 3 product names + first 3 company names
            var concatSeq = ListGenerators.ProductList
                .Take(3)
                .Select(p => p.ProductName)
                .Concat(
                    ListGenerators.CustomerList
                    .Take(3)
                    .Select(c => c.CompanyName)
                );

            // 21. Pair product with customer
            var paired = ListGenerators.ProductList
                .Zip(
                    ListGenerators.CustomerList,
                    (p, c) => $"{p.ProductName} sold to {c.CompanyName}"
                );
        }
    }
}