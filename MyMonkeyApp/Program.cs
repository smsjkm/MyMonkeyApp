
using MonkeyApp;
using System;

namespace MonkeyApp
{
	public class Program
	{
		private const string monkeyArt = """
   .-\"\"\"-.
  / .===. \\
  \\/ 6 6 \\
  ( \\___/ )
___ooo__ooo___
""";

		public static void Main()
		{
			while (true)
			{
				ShowMenu();
				var input = Console.ReadLine();
				Console.WriteLine();
				switch (input)
				{
					case "1":
						ListAllMonkeys();
						break;
					case "2":
						GetMonkeyByName();
						break;
					case "3":
						ShowRandomMonkey();
						break;
					case "4":
						Console.WriteLine("Goodbye!");
						return;
					default:
						Console.WriteLine("Invalid option. Please try again.\n");
						break;
				}
			}
		}

		private static void ShowMonkey(Monkey monkey)
		{
			Console.WriteLine(monkeyArt);
			Console.WriteLine($"Name: {monkey.Name}");
			Console.WriteLine($"Location: {monkey.Location}");
			Console.WriteLine($"Population: {monkey.Population}");
			Console.WriteLine($"Details: {monkey.Details}");
			Console.WriteLine($"Latitude: {monkey.Latitude}");
			Console.WriteLine($"Longitude: {monkey.Longitude}");
			Console.WriteLine($"Accessed: {MonkeyHelper.GetMonkeyAccessCount(monkey.Name)} times");
			Console.WriteLine("============================\n");
		}

		private static void ListAllMonkeys()
		{
			var monkeys = MonkeyHelper.GetMonkeys();
			if (monkeys.Count == 0)
			{
				Console.WriteLine("No monkeys available in the collection.");
				return;
			}
			Console.WriteLine("Available Monkeys:");
			foreach (var m in monkeys)
			{
				Console.WriteLine($"- {m.Name} (Accessed: {MonkeyHelper.GetMonkeyAccessCount(m.Name)} times)");
			}
			Console.WriteLine();
		}

		private static void GetMonkeyByName()
		{
			Console.Write("Enter monkey name: ");
			var name = Console.ReadLine();
			if (string.IsNullOrWhiteSpace(name))
			{
				Console.WriteLine("No name entered.");
				return;
			}
			var monkey = MonkeyHelper.GetMonkeyByName(name);
			if (monkey == null)
			{
				Console.WriteLine($"Monkey '{name}' not found.");
				return;
			}
			ShowMonkey(monkey);
		}

		private static void ShowRandomMonkey()
		{
			var monkey = MonkeyHelper.GetRandomMonkey();
			if (monkey == null)
			{
				Console.WriteLine("No monkeys available in the collection.");
				return;
			}
			ShowMonkey(monkey);
		}

		private static void ShowMenu()
		{
			Console.WriteLine("🐒 Monkey Console Application 🐒");
			Console.WriteLine("1) List all monkeys");
			Console.WriteLine("2) Get details for a specific monkey by name");
			Console.WriteLine("3) Get a random monkey");
			Console.WriteLine("4) Exit");
			Console.Write("Select an option: ");
		}
	}
}


