
using Day_01_G03;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using static Day_01_G03.ListGenerator;
using static System.Net.Mime.MediaTypeNames;
namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Element Operators

            #region Q1 [ Get first Product out of Stock]
            //var result = ProductsList.FirstOrDefault(p=>p.UnitsInStock==0);
            //Console.WriteLine(result);

            #endregion

            #region Q2 [Return the first product whose Price > 1000, unless there is no match, in which case null is returned.]
            //var result = ProductsList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(result);

            #endregion

            #region Q3 [ Retrieve the second number greater than 5]
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Where(n => n > 5).Skip(1).FirstOrDefault();
            //Console.WriteLine(result);

            #endregion

            #endregion

            #region LINQ - Aggregate Operators

            #region Q1 [Uses Count to get the number of odd numbers in the array]
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Count(n => n % 2 != 0);
            //Console.WriteLine(result);

            #endregion

            #region Q2 [Return a list of customers and how many orders each has.]
            //var result = CustomersList.Select(c => new
            //{
            //    c.CustomerID,
            //    c.CustomerName,
            //    c.Address,
            //    c.City,
            //    c.Country,
            //    NumberOfOrders = c.Orders.Count()
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q3 [Return a list of categories and how many products each has]
            //var result = ProductsList.Select(c => new
            //{
            //    c.Category,
            //    NumberOfProducts = ProductsList.Count(p => p.Category == c.Category)
            //}).Distinct();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q4 [Get the total of the numbers in an array]
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Sum();
            //Console.WriteLine(result);

            #endregion

            #region Q5 [Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).]

            //var result = File.ReadAllLines("dictionary_english.txt").Sum(w => w.Length);
            //Console.WriteLine(result);

            #endregion

            #region Q6 [Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).]
            //var arr = File.ReadAllLines("dictionary_english.txt");
            //int minLength = arr.Min(w => w.Length);
            //var result =(from word in arr
            //             where word.Length == minLength
            //             select word).FirstOrDefault();
            //Console.WriteLine(result);

            #endregion

            #region Q7 [Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).]
            //var arr = File.ReadAllLines("dictionary_english.txt");
            //int maxLength = arr.Max(w => w.Length);
            //var result = (from word in arr
            //              where word.Length == maxLength
            //              select word).FirstOrDefault();
            //Console.WriteLine(result);

            #endregion

            #region Q8 [Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).]
            //var arr = File.ReadAllLines("dictionary_english.txt");
            //var Avg = Math.Round(arr.Average(C => C.Length));
            //var res = (from w in arr
            //           where w.Length == Avg
            //           select w).FirstOrDefault();
            //Console.WriteLine(res);

            #endregion

            #region Q9 [Get the total units in stock for each product category.]

            //var result = ProductsList.GroupBy(p => p.Category).Select(c => new
            //{
            //    Category = c.Key,
            //    TotalUnitsInStock = c.Sum(p => p.UnitsInStock)
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q10 [Get the cheapest price among each category's products]
            //var result = ProductsList.GroupBy(p => p.Category).Select(c => new
            //{
            //    Category = c.Key,
            //    CheapestPrice = c.Min(p => p.UnitPrice)
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q11 [ Get the products with the cheapest price in each category (Use Let)]
            //var result = from p in ProductsList
            //             group p by p.Category into c
            //             let cheapestPrice = c.Min(p => p.UnitPrice)
            //             select new
            //             {
            //                 Category = c.Key,
            //                 Products = c.Where(p => p.UnitPrice == cheapestPrice)
            //             };

            //foreach (var category in result)
            //{
            //    Console.WriteLine($"Category : {category.Category}");
            //    foreach (var Product in category.Products)
            //        Console.WriteLine($"\t{Product}");
            //}


            #endregion

            #region Q12 [Get the most expensive price among each category's products.]
            //var result = ProductsList.GroupBy(p => p.Category).Select(c => new
            //{
            //    Category = c.Key,
            //   mostExpensivePrice = c.Max(p => p.UnitPrice)
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q13 [Get the products with the most expensive price in each category.]
            //var result = from p in ProductsList
            //             group p by p.Category into c
            //             let mostExpensivePrice = c.Max(p => p.UnitPrice)
            //             select new
            //             {
            //                 Category = c.Key,
            //                 Products = c.Where(p => p.UnitPrice == mostExpensivePrice)
            //             };

            //foreach (var category in result)
            //{
            //    Console.WriteLine($"Category : {category.Category}");
            //    foreach (var Product in category.Products)
            //        Console.WriteLine($"\t{Product}");
            //}

            #endregion

            #region Q14 [Get the average price of each category's products.]
            //var result = ProductsList.GroupBy(p => p.Category).Select(c => new
            //{
            //    Category = c.Key,
            //    AveragePrice = Math.Round(c.Average(p => p.UnitPrice),2)
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion
            #endregion

            #region LINQ - Set Operators

            #region Q1 [Find the unique Category names from Product List]
            //var result = ProductsList.Select(p => p.Category).Distinct();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q2 [Produce a Sequence containing the unique first letter from both product and customer names.]
            //var productFirstLetters = ProductsList.Select(p => p.ProductName[0]);
            //var customerFirstLetters = CustomersList.Select(c => c.CustomerName[0]);
            //var result = productFirstLetters.Union(customerFirstLetters);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q3 [Create one sequence that contains the common first letter from both product and customer names.]
            //var productFirstLetters = ProductsList.Select(p => p.ProductName[0]);
            //var customerFirstLetters = CustomersList.Select(c => c.CustomerName[0]);
            //var result = productFirstLetters.Intersect(customerFirstLetters);

            //foreach (var item in result)
            //    Console.WriteLine(item);


            #endregion

            #region Q4 [Create one sequence that contains the first letters of product names that are not also first letters of customer names.]
            //var productFirstLetters = ProductsList.Select(p => p.ProductName[0]);
            //var customerFirstLetters = CustomersList.Select(c => c.CustomerName[0]);
            //var result = productFirstLetters.Except(customerFirstLetters);
            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region Q5 [Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates]
           
            //var result = ProductsList.Select(p => p.ProductName.Length > 3? p.ProductName[^3..]: p.ProductName)
            //            .Concat(CustomersList.Select(c => c.CustomerName.Length > 3? c.CustomerName[^3..]: c.CustomerName));

            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #endregion

            #region LINQ - Partitioning Operators
            #region Q1 [Get the first 3 orders from customers in Washington]
            //var result = (from c in CustomersList
            //              where c.Region == "WA"
            //              from o in c.Orders
            //              select o).Take(3);

            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region Q2 [Get all but the first 2 orders from customers in Washington.]
            //var result = (from c in CustomersList
            //              where c.Region == "WA"
            //              from o in c.Orders
            //              select o).Skip(2);

            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region Q3 [Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.]
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.TakeWhile((number, i) => number >= i);
            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region Q4 [Get the elements of the array starting from the first element divisible by 3]
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.SkipWhile(n => n % 3 != 0);
            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region  Q5 [Get the elements of the array starting from the first element less than its position.]
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.SkipWhile((number, index) => number >= index);
            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #endregion

            #region LINQ - Quantifiers
            #region Q1 [ Determine if any of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First) contain the substring 'ei'.]
            //var words = File.ReadAllLines("dictionary_english.txt");
            //bool result = words.Any(w => w.Contains("ei"));
            //Console.WriteLine(result);

            #endregion

            #region Q2 [Return a grouped list of products only for categories that have at least one product that is out of stock.]
            //var result = from p in ProductsList
            //             group p by p.Category into c
            //             where c.Any(p => p.UnitsInStock == 0)
            //             select new
            //             {
            //                 Category = c.Key,
            //                 Products = c
            //             };
            //foreach (var category in result)
            //{
            //    Console.WriteLine($"Category : {category.Category}");
            //    foreach (var Product in category.Products)
            //        Console.WriteLine($"\t{Product}");
            //}

            #endregion

            #region Q3 [Return a grouped list of products only for categories that have all of their products in stock.]
            //var result = from p in ProductsList
            //             group p by p.Category into c
            //             where c.All(p => p.UnitsInStock > 0)
            //             select new
            //             {
            //                 Category = c.Key,
            //                 Products = c
            //             };
            //foreach (var category in result)
            //{
            //    Console.WriteLine($"Category : {category.Category}");
            //    foreach (var Product in category.Products)
            //        Console.WriteLine($"\t{Product}");
            //}

            #endregion

            #endregion

            #region LINQ – Grouping Operators

            #region Q1 [Use group by to partition a list of numbers by their remainder when divided by 5]
            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            //var result = numbers.GroupBy(number => number % 5);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Numbers with a reminder of {item.Key} when devided by 5");
            //    foreach( var item2 in item) 
            //        Console.WriteLine(item2);

            //}

            #endregion

            #region Q2 [Uses group by to partition a list of words by their first letter Use dictionary_english.txt for Input]
            //var words = File.ReadAllLines("dictionary_english.txt");
            //var result = words.GroupBy(w => w[0]);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"letter :{item.Key}");
            //    foreach (var word in item)
            //    {
            //        Console.WriteLine($"\t{word}");
            //    }
            //}

            #endregion

            #region Q3 [Use Group By with a custom comparer that matches words that are consists of the same Characters Together]
            //string[] Arr = { "from", "salt", "earn", " last", "near", "form" };

            //var result = Arr.GroupBy(word => String.Concat(word.OrderBy(c => c)));
            //foreach (var item in result)
            //{

            //    foreach (var word in item)
            //    {
            //        Console.WriteLine(word);
            //    }
            //    Console.WriteLine(". . . .");
            //}

            #endregion

            #endregion


        }
    }
}
