using Day_01_G01;
using System;
using System.Diagnostics;
using System.Threading;
using System.Xml.Linq;
using static Day_01_G01.ListGenerator;
using static Day_01_G01.Order;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace linq01
   
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q1. Return a sequence of just the names of a list of products.
            var ProuductName = ProductList.Select(P => P.ProductName);

            foreach (var name in ProuductName)
            {
                Console.WriteLine(name);
            }

            //Q2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var ProducedWords = words.Select (x => new
            {
                UpperCase = x.ToUpper(),
                LowerCase = x.ToLower()
            });
            foreach (var word in ProducedWords)
            {
                Console.WriteLine(word);
            }

            //Q3. Returns all pairs of numbers from both arrays such that the number from numbersA is less
            //than the number from numbersB.
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };
            var Pairs = from a in numbersA
                        from b in numbersB
                        where a<b
                        select new {A = a, B = b};
            foreach (var word in Pairs)
            {
                Console.WriteLine($"{word.A} is less than {word.B}");
            }

            //Q4. Select all orders where the order total is less than 500.00.
            var orderlessthan500 = CustomerList.SelectMany(x => x.Orders.Where(x => x.Total<500));
            foreach (var order in orderlessthan500)
            {
                Console.WriteLine(order.OrderID);
            }

            //Q5.Determine if the value of int in an array match their position in the array.
            //5: False
            //4: False
            //1: False
            //3: True . . . . . . . . . . . .

            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var check = Arr.Where((value, index) => value == index);

            foreach(var Match  in check)
            {
                Console.WriteLine(Match);
            }

            //Restriction Operators
            //Q1. Find all products that are out of stock.
            var OutOfStock = ProductList.Where(x => x.UnitsInStock == 0);
            foreach(var result  in OutOfStock)
            {
                Console.WriteLine(result);
            }

            //2. Find all products that are in stock and cost more than 3.00 per unit.
            var product = ProductList.Where(x => x.UnitsInStock > 0 && x.UnitPrice > 3);
            foreach (var result in product)
            {
                Console.WriteLine(result);
            }

            //3.Returns Numbers whose Position is Match their value int[] Arr = {3,4,2,0,1,5,6};
            int[] arr = { 3, 4, 2, 0, 1, 5, 6 };
            var match = arr.Where((value, index) => value == index);
            foreach (var result in match)
            {
                Console.WriteLine(result);
            }

            //4.Produce a sequence containing some properties of Products, including UnitPrice which is
            //renamed to Price in the result
            var Products = ProductList.Select(product => new { product.ProductID, product.ProductName, Price = product.UnitPrice });
            foreach (var result in Products)
            {
                Console.WriteLine(result);
            }

            //5.Select all orders where the order was made in 1998 or later.
            var Order = CustomerList.SelectMany(x => x.Orders).Where(x => Convert.ToDateTime(x.OrderDate).Year >= 1998);
            foreach (var result in Order)
            {
                Console.WriteLine(result);
            }

            //Ordering Operators
            //1. Sort a list of products by name
            var ProductsName = ProductList.OrderBy(x => x.ProductName);
            foreach (var result in ProductsName)
            {
                Console.WriteLine(result);
            }

            //2. Sort a list of products by units in stock from highest to lowest.
            var productinstock = ProductList.OrderByDescending(product => product.UnitsInStock > 0);
            foreach (var result in productinstock)
            {
                Console.WriteLine(result);
            }

            //3. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            string[] Array = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            var SortByDigits = Array.OrderBy(x => x.Length).ThenBy(x => x);
            foreach (var result in SortByDigits)
            {
                Console.WriteLine(result);
            }

            //4. Sort a list of products, first by category, and then by unit price, from highest to lowest.
            var ProCategory = ProductList.OrderBy(x => x.Category).ThenByDescending(x => x.UnitPrice);
            foreach (var result in ProCategory)
            {
                Console.WriteLine(result);
            }

            //5. Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            string[] array = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var Sort = array.OrderBy(x => x.Length).ThenByDescending(x => x, StringComparer.OrdinalIgnoreCase);
            foreach (var r in SortByDigits)
            {
                Console.WriteLine(r);
            }

            //6. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in
            //the original array.
            string[] A = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            var a = A.Where(x => x[1] == 'i').Reverse();
            foreach (var r in a)
            {
                Console.WriteLine(r);
            }
        }
    }
}
