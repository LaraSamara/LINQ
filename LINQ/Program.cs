using static LINQ.DataSources.Source;

namespace LINQ
{
	internal class Program
	{
		static void Main(string[] args)
		{
			#region Assignment 02 Solutions

			// 1) Get top 3 most expensive products
			PrintTitle("1) Top 3 most expensive products");

			var top3MostExpensive = ProductList
				.OrderByDescending(p => p.UnitPrice)
				.Take(3);

			foreach (var product in top3MostExpensive)
				Console.WriteLine($"{product.ProductName} - {product.UnitPrice:C}");

			PrintSeparator();

			// 2) Show page 2 of products, with page size = 5
			PrintTitle("2) Page 2 of products, page size = 5");

			int pageNumber = 2;
			int pageSize = 5;

			var page2Products = ProductList
				.OrderBy(p => p.ProductID)
				.Skip((pageNumber - 1) * pageSize)
				.Take(pageSize);

			foreach (var product in page2Products)
				Console.WriteLine($"{product.ProductID} - {product.ProductName}");

			PrintSeparator();

			// 3) Take products from the list as long as Their UnitPrice is less than $25 (list is ordered by price)
			PrintTitle("3) Products while price < $25");

			var productsLessThan25 = ProductList
				.OrderBy(p => p.UnitPrice)
				.TakeWhile(p => p.UnitPrice < 25m);

			foreach (var product in productsLessThan25)
				Console.WriteLine($"{product.ProductName} - {product.UnitPrice:C}");

			PrintSeparator();

			// 4) Check if ALL products in the "Seafood" category are in stock
			PrintTitle("4) Are all Seafood products in stock?");

			bool allSeafoodInStock = ProductList
				.Where(p => p.Category == "Seafood")
				.All(p => p.UnitsInStock > 0);

			Console.WriteLine(allSeafoodInStock);

			PrintSeparator();

			// 5) Check if the ID list contains 9
			PrintTitle("5) Does ids contain 9?");

			int[] ids = { 3, 9, 13, 18 };
			bool containsNine = ids.Contains(9);

			Console.WriteLine(containsNine);

			PrintSeparator();

			// 6) Group all products by Category and print each group with its product count
			PrintTitle("6) Group products by category with count");

			var groupedByCategory = ProductList
				.GroupBy(p => p.Category);

			foreach (var group in groupedByCategory)
			{
				Console.WriteLine($"{group.Key} ({group.Count()} products)");
				foreach (var product in group)
					Console.WriteLine($"   - {product.ProductName}");
			}

			PrintSeparator();

			// 7) Group products by Category and project only product names per group
			PrintTitle("7) Group products by category and select names only");

			var categoryWithProductNames = ProductList
				.GroupBy(p => p.Category)
				.Select(g => new
				{
					Category = g.Key,
					ProductNames = g.Select(p => p.ProductName)
				});

			foreach (var group in categoryWithProductNames)
			{
				Console.WriteLine(group.Category);
				foreach (var name in group.ProductNames)
					Console.WriteLine($"   - {name}");
			}

			PrintSeparator();

			// 8) Find all categories that have MORE THAN 3 products
			PrintTitle("8) Categories with more than 3 products");

			var categoriesMoreThan3 = ProductList
				.GroupBy(p => p.Category)
				.Where(g => g.Count() > 3)
				.Select(g => new
				{
					Category = g.Key,
					Count = g.Count()
				});

			foreach (var item in categoriesMoreThan3)
				Console.WriteLine($"{item.Category} - {item.Count}");

			PrintSeparator();

			// 9) Using QUERY SYNTAX, group customers by Country, and for each group select { Country, Count, TotalOrderValue }
			PrintTitle("9) Customers grouped by country (Query Syntax)");

			var customersByCountry =
				from c in CustomerList
				group c by c.Country into countryGroup
				select new
				{
					Country = countryGroup.Key,
					Count = countryGroup.Count(),
					TotalOrderValue = countryGroup.SelectMany(c => c.Orders).Sum(o => o.Total)
				};

			foreach (var item in customersByCountry)
				Console.WriteLine($"{item.Country} - Count: {item.Count}, Total Orders: {item.TotalOrderValue:C}");

			PrintSeparator();

			// 10) Calculate the total number of units in stock across all products
			PrintTitle("10) Total units in stock");

			int totalUnitsInStock = ProductList.Sum(p => p.UnitsInStock);

			Console.WriteLine(totalUnitsInStock);

			PrintSeparator();

			// 11) Find the CHEAPEST and MOST EXPENSIVE product prices
			PrintTitle("11) Cheapest and most expensive product prices");

			decimal cheapestPrice = ProductList.Min(p => p.UnitPrice);
			decimal mostExpensivePrice = ProductList.Max(p => p.UnitPrice);

			Console.WriteLine($"Cheapest Price: {cheapestPrice:C}");
			Console.WriteLine($"Most Expensive Price: {mostExpensivePrice:C}");

			PrintSeparator();

			// 12) Get a distinct list of all product categories
			PrintTitle("12) Distinct product categories");

			var distinctCategories = ProductList
				.Select(p => p.Category)
				.Distinct();

			foreach (var category in distinctCategories)
				Console.WriteLine(category);

			PrintSeparator();

			// 13) Find product IDs that are in setA but NOT in setB
			PrintTitle("13) IDs in setA but not in setB");

			int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
			int[] setB = { 3, 6, 9, 12, 15, 13 };

			var idsOnlyInSetA = setA.Except(setB);

			foreach (var id in idsOnlyInSetA)
				Console.WriteLine(id);

			PrintSeparator();

			// 14) Find countries that appear in list1 but NOT in list2 (case-insensitive)
			PrintTitle("14) Countries in list1 but not in list2 (case-insensitive)");

			string[] list1 = { "Germany", "France", "UK", "Spain" };
			string[] list2 = { "france", "SPAIN", "Italy" };

			var countriesOnlyInList1 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

			foreach (var country in countriesOnlyInList1)
				Console.WriteLine(country);

			PrintSeparator();

			// 15) Build a Dictionary<int, Product> keyed by ProductID. Then retrieve and print the product with ID = 18
			PrintTitle("15) Dictionary<ProductID, Product> and get product 18");

			var productsDictionary = ProductList.ToDictionary(p => p.ProductID);

			if (productsDictionary.TryGetValue(18, out var product18))
			{
				Console.WriteLine($"ID: {product18.ProductID}");
				Console.WriteLine($"Name: {product18.ProductName}");
				Console.WriteLine($"Category: {product18.Category}");
				Console.WriteLine($"Price: {product18.UnitPrice:C}");
				Console.WriteLine($"Units In Stock: {product18.UnitsInStock}");
			}
			else
			{
				Console.WriteLine("Product with ID = 18 was not found.");
			}

			PrintSeparator();

			// 16) Get the first product whose price is greater than $50
			PrintTitle("16) First product with price > $50");

			var firstProductOver50 = ProductList.First(p => p.UnitPrice > 50m);

			Console.WriteLine($"{firstProductOver50.ProductName} - {firstProductOver50.UnitPrice:C}");

			PrintSeparator();

			// 17) Try to get the first product with a price > $500. it returns null instead of throwing
			PrintTitle("17) First product with price > $500 or null");

			var firstProductOver500 = ProductList.FirstOrDefault(p => p.UnitPrice > 500m);

			if (firstProductOver500 is null)
				Console.WriteLine("No product found.");
			else
				Console.WriteLine($"{firstProductOver500.ProductName} - {firstProductOver500.UnitPrice:C}");

			PrintSeparator();

			// 18) Generate a multiplication table row for 7
			PrintTitle("18) Multiplication row for 7");

			var multiplicationRowFor7 = Enumerable.Range(1, 10)
				.Select(n => $"7 x {n} = {7 * n}");

			foreach (var row in multiplicationRowFor7)
				Console.WriteLine(row);

			PrintSeparator();

			// 19) Generate even numbers between 1 and 30
			PrintTitle("19) Even numbers between 1 and 30");

			var evenNumbers = Enumerable.Range(1, 30)
				.Where(n => n % 2 == 0);

			foreach (var number in evenNumbers)
				Console.WriteLine(number);

			PrintSeparator();

			// 20) Concatenate the first 3 product names with the first 3 customer company names into a single sequence
			PrintTitle("20) Concat first 3 product names with first 3 customer company names");

			var first3ProductNames = ProductList
				.Take(3)
				.Select(p => p.ProductName);

			var first3CustomerCompanyNames = CustomerList
				.Take(3)
				.Select(c => c.CompanyName);

			var concatenatedSequence = first3ProductNames.Concat(first3CustomerCompanyNames);

			foreach (var item in concatenatedSequence)
				Console.WriteLine(item);

			PrintSeparator();

			// 21) Pair each product with a customer (by position) and produce a string "ProductName sold to CompanyName"
			PrintTitle("21) Zip products with customers");

			var productCustomerPairs = ProductList.Zip(
				CustomerList,
				(product, customer) => $"{product.ProductName} sold to {customer.CompanyName}"
			);

			foreach (var pair in productCustomerPairs)
				Console.WriteLine(pair);

			PrintSeparator();

			#endregion
		}

		static void PrintTitle(string title)
		{
			Console.WriteLine(title);
			Console.WriteLine(new string('=', title.Length));
		}

		static void PrintSeparator()
		{
			Console.WriteLine();
			Console.WriteLine(new string('-', 60));
			Console.WriteLine();
		}
	}
}