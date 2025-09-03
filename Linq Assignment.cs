using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqTasks
{
    // Model classes
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public double Total { get; set; }
    }

    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public Order[] Orders { get; set; }
    }

    // Data generator
    public static class ListGenerators
    {
        public static List<Product> ProductList { get; set; }
        public static List<Customer> CustomerList { get; set; }

        static ListGenerators()
        {
            ProductList = new List<Product>()
            {
                new Product {ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18.00M, UnitsInStock = 100},
                new Product{ ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19.0000M, UnitsInStock = 17 },
                new Product{ ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10.0000M, UnitsInStock = 13 },
                new Product { ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22.0000M, UnitsInStock = 53 },
                new Product { ProductID = 5, ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments", UnitPrice = 21.3500M, UnitsInStock = 0 },
                new Product { ProductID = 6, ProductName = "Grandma's Boysenberry Spread", Category = "Condiments", UnitPrice = 25.0000M, UnitsInStock = 120 },
                new Product { ProductID = 7, ProductName = "Uncle Bob's Organic Dried Pears", Category = "Produce", UnitPrice = 30.0000M, UnitsInStock = 15 },
                new Product { ProductID = 8, ProductName = "Northwoods Cranberry Sauce", Category = "Condiments", UnitPrice = 40.0000M, UnitsInStock = 6 },
                new Product { ProductID = 9, ProductName = "Mishi Kobe Niku", Category = "Meat/Poultry", UnitPrice = 97.0000M, UnitsInStock = 29 },
                new Product { ProductID = 10, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31.0000M, UnitsInStock = 31 },
                // ... (rest of product data you provided)
            };

            CustomerList = new List<Customer>()
            {
                new Customer
                {
                    Id = 212,
                    Name = "Ahmed Ali",
                    Address = "Obere Str. 57",
                    City = "Berlin",
                    PostalCode = "12209",
                    Country = "Germany",
                    Phone = "030-0074321",
                    Fax = "030-0076545",
                    Orders = new Order[]
                    {
                        new Order { Id = 10643, OrderDate = new DateTime(1997, 8, 25), Total = 814.50 },
                        new Order { Id = 10692, OrderDate = new DateTime(1997, 10, 3), Total = 878.00 },
                        new Order { Id = 10702, OrderDate = new DateTime(1997, 10, 13), Total = 330.00 },
                        new Order { Id = 10835, OrderDate = new DateTime(1998, 1, 15), Total = 845.80 },
                        new Order { Id = 10952, OrderDate = new DateTime(1998, 3, 16), Total = 471.20 },
                        new Order { Id = 11011, OrderDate = new DateTime(1998, 4, 9), Total = 933.50 },
                    }
                },
                new Customer
                {
                    Id = 323,
                    Name = "Ana Trujillo Emparedados y helados",
                    Address = "Avda. de la Constitución 2222",
                    City = "México D.F.",
                    PostalCode = "05021",
                    Country = "Mexico",
                    Phone = "(5) 555-4729",
                    Fax = "(5) 555-3745",
                    Orders = new Order[]
                    {
                        new Order { Id = 10308, OrderDate = new DateTime(1996, 9, 18), Total = 88.80 },
                        new Order { Id = 10625, OrderDate = new DateTime(1997, 8, 8), Total = 479.75 },
                        new Order { Id = 10759, OrderDate = new DateTime(1997, 11, 28), Total = 320.00 },
                        new Order { Id = 10926, OrderDate = new DateTime(1998, 3, 4), Total = 514.40 },
                    }
                },
                new Customer
                {
                    Id = 0,
                    Name = "Antonio Moreno Taquería",
                    Address = "Mataderos 2312",
                    City = "México D.F.",
                    PostalCode = "05023",
                    Country = "Mexico",
                    Phone = "(5) 555-3932",
                    Orders = new Order[]
                    {
                        new Order { Id = 10365, OrderDate = new DateTime(1996, 11, 27), Total = 403.20 },
                        new Order { Id = 10507, OrderDate = new DateTime(1997, 4, 15), Total = 749.06 },
                        new Order { Id = 10535, OrderDate = new DateTime(1997, 5, 13), Total = 1940.85 },
                        new Order { Id = 10573, OrderDate = new DateTime(1997, 6, 19), Total = 2082.00 },
                        new Order { Id = 10677, OrderDate = new DateTime(1997, 9, 22), Total = 813.36 },
                        new Order { Id = 10682, OrderDate = new DateTime(1997, 9, 25), Total = 375.50 },
                        new Order { Id = 10856, OrderDate = new DateTime(1998, 1, 28), Total = 660.00 },
                    }
                }
            };
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            string[] words1 = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            string[] words2 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            #region Restriction Operators - Q1: Find all products that are out of stock
            var outOfStock = ListGenerators.ProductList.Where(p => p.UnitsInStock == 0);
            foreach (var p in outOfStock)
                Console.WriteLine($"Out of stock: {p.ProductName}");
            #endregion

            #region Restriction Operators - Q2: Products in stock and cost > 3
            var expensiveProducts = ListGenerators.ProductList
                .Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3);
            foreach (var p in expensiveProducts)
                Console.WriteLine($"In stock > 3: {p.ProductName}, {p.UnitPrice}");
            #endregion

            #region Restriction Operators - Q3: Digits whose name is shorter than their value
            var shortDigits = digits.Where((d, i) => d.Length < i);
            foreach (var d in shortDigits)
                Console.WriteLine($"Digit shorter: {d}");
            #endregion

            #region Element Operators - Q1: Get first Product out of Stock
            var firstOutOfStock = ListGenerators.ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine($"First out of stock: {firstOutOfStock?.ProductName}");
            #endregion

            #region Element Operators - Q2: First product with price > 1000 or null
            var expensiveProduct = ListGenerators.ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(expensiveProduct != null ? expensiveProduct.ProductName : "No match");
            #endregion

            #region Element Operators - Q3: Second number greater than 5
            var secondNum = numbers.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine($"Second number > 5: {secondNum}");
            #endregion

            #region Aggregate Operators - Q1: Count odd numbers
            var oddCount = numbers.Count(n => n % 2 == 1);
            Console.WriteLine($"Odd count: {oddCount}");
            #endregion

            #region Aggregate Operators - Q2: Customers and order count
            var custOrders = ListGenerators.CustomerList
                .Select(c => new { c.Name, Orders = c.Orders.Count() });
            foreach (var c in custOrders)
                Console.WriteLine($"{c.Name} - Orders: {c.Orders}");
            #endregion

            #region Aggregate Operators - Q3: Categories and product count
            var catProducts = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() });
            foreach (var c in catProducts)
                Console.WriteLine($"{c.Category} - {c.Count}");
            #endregion

            #region Aggregate Operators - Q4: Total of numbers in array
            var totalNumbers = numbers.Sum();
            Console.WriteLine($"Sum: {totalNumbers}");
            #endregion

            #region Aggregate Operators - Q6: Total units in stock for each category
            var totalUnits = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Total = g.Sum(p => p.UnitsInStock) });
            foreach (var c in totalUnits)
                Console.WriteLine($"{c.Category} - Units: {c.Total}");
            #endregion

            #region Aggregate Operators - Q8: Cheapest price in each category
            var cheapest = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, MinPrice = g.Min(p => p.UnitPrice) });
            foreach (var c in cheapest)
                Console.WriteLine($"{c.Category} - Min: {c.MinPrice}");
            #endregion

            #region Aggregate Operators - Q11: Most expensive price in each category
            var maxPrice = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, MaxPrice = g.Max(p => p.UnitPrice) });
            foreach (var c in maxPrice)
                Console.WriteLine($"{c.Category} - Max: {c.MaxPrice}");
            #endregion

            #region Aggregate Operators - Q14: Average price of each category's products
            var avgPrice = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Avg = g.Average(p => p.UnitPrice) });
            foreach (var c in avgPrice)
                Console.WriteLine($"{c.Category} - Avg: {c.Avg}");
            #endregion

            #region Ordering Operators - Q1: Sort products by name
            var sortedProducts = ListGenerators.ProductList.OrderBy(p => p.ProductName);
            foreach (var p in sortedProducts)
                Console.WriteLine(p.ProductName);
            #endregion

            #region Ordering Operators - Q2: Case-insensitive sort of words
            var sortedWords = words2.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            foreach (var w in sortedWords)
                Console.WriteLine(w);
            #endregion

            #region Ordering Operators - Q3: Sort products by units in stock desc
            var stockDesc = ListGenerators.ProductList.OrderByDescending(p => p.UnitsInStock);
            foreach (var p in stockDesc)
                Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");
            #endregion

            #region Ordering Operators - Q4: Sort digits by length then alphabetically
            var sortedDigits = digits.OrderBy(d => d.Length).ThenBy(d => d);
            foreach (var d in sortedDigits)
                Console.WriteLine(d);
            #endregion

            #region Ordering Operators - Q6: Sort products by category then price desc
            var sortCatPrice = ListGenerators.ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);
            foreach (var p in sortCatPrice)
                Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");
            #endregion

            #region Transformation Operators - Q1: Return product names
            var prodNames = ListGenerators.ProductList.Select(p => p.ProductName);
            foreach (var n in prodNames)
                Console.WriteLine(n);
            #endregion

            #region Transformation Operators - Q2: Upper and lower words
            var upperLower = words1.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
            foreach (var w in upperLower)
                Console.WriteLine($"{w.Upper} | {w.Lower}");
            #endregion

            #region Transformation Operators - Q3: Products with selected properties
            var prodProps = ListGenerators.ProductList
                .Select(p => new { p.ProductName, Price = p.UnitPrice });
            foreach (var p in prodProps)
                Console.WriteLine($"{p.ProductName} - {p.Price}");
            #endregion

            #region Partitioning Operators - Q3: TakeWhile numbers >= position
            var takeWhile = numbers.TakeWhile((n, i) => n >= i);
            foreach (var n in takeWhile)
                Console.WriteLine(n);
            #endregion

            #region Partitioning Operators - Q4: Skip until divisible by 3
            var skipUntilDiv3 = numbers.SkipWhile(n => n % 3 != 0);
            foreach (var n in skipUntilDiv3)
                Console.WriteLine(n);
            #endregion

            #region Partitioning Operators - Q5: Skip until number < position
            var skipUntilLess = numbers.SkipWhile((n, i) => n >= i);
            foreach (var n in skipUntilLess)
                Console.WriteLine(n);
            #endregion

            #region Quantifiers - Q1: Any word contains "ei"
            string[] dict = { "receive", "deceive", "science", "height" }; // sample
            bool containsEi = dict.Any(w => w.Contains("ei"));
            Console.WriteLine($"Any word contains 'ei': {containsEi}");
            #endregion

            #region Quantifiers - Q2: Categories with at least one product out of stock
            var someOut = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Where(g => g.Any(p => p.UnitsInStock == 0));
            foreach (var g in someOut)
                Console.WriteLine($"Category {g.Key} has some out of stock");
            #endregion

            #region Quantifiers - Q3: Categories with all products in stock
            var allIn = ListGenerators.ProductList
                .GroupBy(p => p.Category)
                .Where(g => g.All(p => p.UnitsInStock > 0));
            foreach (var g in allIn)
                Console.WriteLine($"Category {g.Key} all in stock");
            #endregion
        }
    }
}
