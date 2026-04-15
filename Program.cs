using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Runtime.ConstrainedExecution;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    internal class Program
    {
       
            static void Main(string[] args)
            {
                List<Product> catalog = new()
 {
  new Product { ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18.0000M, UnitsInStock = 39 },
            new Product { ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19.0000M, UnitsInStock = 17 },
            new Product { ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10.0000M, UnitsInStock = 13 },
            new Product { ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22.0000M, UnitsInStock = 53 },
            new Product { ProductID = 5, ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments", UnitPrice = 21.3500M, UnitsInStock = 0 },
            new Product { ProductID = 6, ProductName = "Grandma's Boysenberry Spread", Category = "Condiments", UnitPrice = 25.0000M, UnitsInStock = 120 },
            new Product { ProductID = 7, ProductName = "Uncle Bob's Organic Dried Pears", Category = "Produce", UnitPrice = 30.0000M, UnitsInStock = 15 },
            new Product { ProductID = 8, ProductName = "Northwoods Cranberry Sauce", Category = "Condiments", UnitPrice = 40.0000M, UnitsInStock = 6 },
            new Product { ProductID = 9, ProductName = "Mishi Kobe Niku", Category = "Meat/Poultry", UnitPrice = 97.0000M, UnitsInStock = 29 },
            new Product { ProductID = 10, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31.0000M, UnitsInStock = 31 },

 };
                List<Customer> CustomerList = new()
        {
            new Customer
            {
                CustomerID = "ALFKI",
                CompanyName = "Alfreds Futterkiste",
                Address = "Obere Str. 57",
                City = "Berlin",
                Region = "",
                PostalCode = "12209",
                Country = "Germany",
                Phone = "030-0074321",
                Orders = new Order[]
                {
                    new() { OrderID = 10643, OrderDate = new DateTime(1997, 8, 25), Total = 814.50m },

                }
            },
            new Customer
            {
                CustomerID = "ANATR",
                CompanyName = "Ana Trujillo Emparedados y helados",
                Address = "Avda.de la Constitución 2222",
                City = "México D.F.",
                Region = "",
                PostalCode = "05021",
                Country = "Mexico",
                Phone = "(5) 555-4729",
                Orders = new Order[]
                {
                    new() { OrderID = 10308, OrderDate = new DateTime(1996, 9, 18), Total = 88.80m },

                }
            },
            new Customer
            {
                CustomerID = "ANTON",
                CompanyName = "Antonio Moreno Taquería",
                Address = "Mataderos  2312",
                City = "México D.F.",
                Region = "",
                PostalCode = "05023",
                Country = "Mexico",
                Phone = "(5) 555-3932",
                Orders = new Order[]
                {
                    new() { OrderID = 10365, OrderDate = new DateTime(1996, 11, 27), Total = 403.20m },
                    new() { OrderID = 10507, OrderDate = new DateTime(1997, 4, 15), Total = 749.06m },
                    new() { OrderID = 10535, OrderDate = new DateTime(1997, 5, 13), Total = 1940.85m },

                }
            }};
            #region Question01
            //var result = catalog.OrderByDescending(p => p.UnitPrice).Take(3);
            //foreach (var item in result) { Console.WriteLine(item); }
            //Console.WriteLine("=============================");
            #endregion

            #region Question02
            //var result2 = catalog.Skip(5).Take(5);  // Skip((pageNumber - 1) * pageSize)
            //foreach (var item in result2) { Console.WriteLine(item); }
            //Console.WriteLine("=============================");
            #endregion

            #region Question03          
            //var result3 = catalog.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
            //foreach (var item in result3) { Console.WriteLine(item); }
            //Console.WriteLine("=============================");
            #endregion

            #region Question04
            //var result4 = catalog.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
            //Console.WriteLine(result4);
            //Console.WriteLine("=============================");
            #endregion

            #region Question05
            //int[] ids = { 3, 9, 13, 18 };
            //var result5 = ids.Contains(9);
            //Console.WriteLine(result5);
            //Console.WriteLine("=============================");
            #endregion
            #region Question06
            //var result6 = catalog.GroupBy(p => p.Category);
            //foreach (var group in result6)
            //{
            //    Console.WriteLine($"Category: {group.Key}, Count: {group.Count()}");
            //    foreach (var item in group)
            //    {
            //        Console.WriteLine($"  - {item.ProductName}");
            //    }
            //}
            #endregion
            #region Question07
            //var result7 = catalog.GroupBy(p => p.Category);
            //foreach (var group in result7)
            //{
            //    foreach (var item in group)
            //    {
            //        Console.WriteLine($"Category: {group.Key}, Product Name: {item.ProductName}");
            //    }

            //}
            #endregion
            #region Question08
            //var result = catalog.GroupBy(p => p.Category).Where(g => g.Count() >= 3);
            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Category: {group.Key}, Count: {group.Count()}");
            //}
            #endregion
            #region Question09
            //      var result9 =from c in CustomerList
            //group c by c.Country into g 
            //select new
            //{
            //    Country = g.Key, 
            //    Count = g.Count(),
            //    TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
            //};
            //      foreach (var item in result9)
            //      {
            //          Console.WriteLine(item);
            //      }
            #endregion
            #region Question10
            //var totalStock = catalog.Sum(p => p.UnitsInStock);
            //Console.WriteLine($"Total Units in Stock: {totalStock}");
            #endregion
            #region Question11
            //var minPrice = catalog.Min(p => p.UnitPrice);
            //var maxPrice = catalog.Max(p => p.UnitPrice);
            //Console.WriteLine($"CHEAPEST product prices: {minPrice}");
            //Console.WriteLine($"MOST EXPENSIVE product prices: {maxPrice}");
            #endregion
            #region Question12  
            // var categories = catalog.Select(p => p.Category).Distinct();
            //foreach (var category in categories)
            // {
            //     Console.WriteLine(category);
            // }
            #endregion
            #region Question13
            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };
            //var result = setA.Except(setB);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}   
            #endregion
            #region Question14  
            //string[] list1 = { "Germany", "France", "UK", "Spain" };
            //string[] list2 = { "france", "SPAIN", "Italy" };

            //var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);//(case-insensitive)

            //foreach (var country in result)
            //{
            //    Console.WriteLine(country);
            //}
            #endregion
            #region Question15  
            //var productDictionary = catalog.ToDictionary(p => p.ProductID);

            //if (productDictionary.TryGetValue(18, out var product))
            //{
            //    Console.WriteLine(product);
            //}else             {
            //    Console.WriteLine("Product with ID 18 not found.");
            //}   
            #endregion
            #region Question16
            //var result1 = catalog.First(p => p.UnitPrice > 50);
            //Console.WriteLine(result1);
            #endregion
            #region Question17
            //var result= catalog.FirstOrDefault(p => p.UnitPrice > 500);//not found return null
            //Console.WriteLine(result);
            #endregion
            #region Question18
            //var result= Enumerable.Range(1, 10)
            //             .Select(x => 7 * x);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Question19
            //var result19 = Enumerable.Range(1, 30) .Where(x => x % 2 == 0); 
            //foreach (var item in result19)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Question20

            //var result = catalog.Take(3).Select(p => p.ProductName).Concat(CustomerList.Take(3).Select(c => c.CompanyName));


            //  foreach (var item in result)
            //  {
            //      Console.WriteLine(item);
            //  }
            #endregion
            #region Question21
            var result = catalog.Zip(CustomerList,(p, c) => $"{p.ProductName} sold to {c.CompanyName}");

            foreach (var item in result) 
            {
                Console.WriteLine(item);
            }
            #endregion
        }
    }
    }

