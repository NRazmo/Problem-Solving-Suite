using System;
using System.Collections.Generic;
using System.Linq;

namespace MultiOptionProgram
{
    class Program
    {
        static void Main(string[] args)
        {
            bool showMenu = true;
            while (showMenu)
            {
                showMenu = MainMenu();
            }
        }

        private static bool MainMenu()
        {
            Console.Clear();
            Console.WriteLine("Choose one of the following options:");
            Console.WriteLine("1) Energy Calculator");
            Console.WriteLine("2) Products List");
            Console.WriteLine("3) Character Encoder");
            Console.WriteLine("4) End Program");
            Console.Write("\r\nEnter one of the four options available: ");

            switch (Console.ReadLine())
            {
                case "1":
                    EnergyCalculator();
                    return true;
                case "2":
                    ProductsList();
                    return true;
                case "3":
                    CharacterEncoder();
                    return true;
                case "4":
                    return false;
                default:
                    Console.WriteLine("\r\nInvalid selection. Press Enter to try again.");
                    Console.ReadLine();
                    return true;
            }
        }

        //TEST DATA
        //Input 1: 
        //Enter the name of the appliance: fridge
        //Enter the power rating of the appliance(in watts): 750
        //Enter the number of hours the appliance is used per day: 24

        //Result:
        //Energy Usage Report for fridge:
        //- Daily Energy Usage: 18.00 kWh
        //- Monthly Energy Usage: 540.00 kWh
        //- Yearly Energy Usage: 6570.00 kWh

        //Input 2:
        //Enter the name of the appliance: microwave
        //Enter the power rating of the appliance(in watts): 500
        //Enter the number of hours the appliance is used per day: 1

        //Result:
        //Energy Usage Report for microwave:
        //- Daily Energy Usage: 0.50 kWh
        //- Monthly Energy Usage: 15.00 kWh
        //- Yearly Energy Usage: 182.50 kWh

        //Input 3:
        //Energy Usage Calculator
        //Enter the name of the appliance: heater
        //Enter the power rating of the appliance(in watts): 2000
        //Enter the number of hours the appliance is used per day: 12

        //Result:
        //Energy Usage Calculator
        //Enter the name of the appliance: heater
        //Enter the power rating of the appliance(in watts): 2000
        //Enter the number of hours the appliance is used per day: 12

        private static void EnergyCalculator()
        {
            Console.Clear();
            Console.WriteLine("Energy Usage Calculator");

            Console.Write("Enter the name of the appliance: ");
            string applianceName = Console.ReadLine();

            Console.Write("Enter the power rating of the appliance (in watts): ");
            if (!double.TryParse(Console.ReadLine(), out double powerRating))
            {
                Console.WriteLine("Invalid input. Please enter a numeric value for the power rating.");
                ReturnToMenu();
                return;
            }

            Console.Write("Enter the number of hours the appliance is used per day: ");
            if (!double.TryParse(Console.ReadLine(), out double hoursPerDay))
            {
                Console.WriteLine("Invalid input. Please enter a numeric value for the hours used.");
                ReturnToMenu();
                return;
            }

            double dailyEnergyUsage = powerRating * hoursPerDay / 1000; 
            double monthlyEnergyUsage = dailyEnergyUsage * 30;
            double yearlyEnergyUsage = dailyEnergyUsage * 365;

            Console.Clear();
            Console.WriteLine($"Energy Usage Report for {applianceName}:");
            Console.WriteLine($"- Daily Energy Usage: {dailyEnergyUsage:F2} kWh");
            Console.WriteLine($"- Monthly Energy Usage: {monthlyEnergyUsage:F2} kWh");
            Console.WriteLine($"- Yearly Energy Usage: {yearlyEnergyUsage:F2} kWh");

            ReturnToMenu();
        }

        //TEST DATA
        //1. Add Product per Category
        //2. List Product Details
        //3. Exit

        //Enter your choice:
        //INPUT: 1

        //Please select product category:
        //1. Fruit & Vegetables
        //2. Bakery
        //3. Dairy
        //4. Exit
        //INPUT: 1

        //Selected Category: Fruit & Vegetables

        //Enter name of product: banana
        //Enter cost of one unit(£): 1.8
        //Enter quantity of items: 4

        //Product added successfully!

        //1. Add Product per Category
        //2. List Product Details
        //3. Exit

        //Enter your choice:
        //INPUT: 1

        //Please select product category:
        //1. Fruit & Vegetables
        //2. Bakery
        //3. Dairy
        //4. Exit
        //INPUT: 2

        //Selected Category: Bakery

        //Enter name of product: Bread
        //Enter cost of one unit(£): 1.45
        //Enter quantity of items: 2

        //Product added successfully!

        //1. Add Product per Category
        //2. List Product Details
        //3. Exit

        //Enter your choice:
        //INPUT: 1

        //Please select product category:
        //1. Fruit & Vegetables
        //2. Bakery
        //3. Dairy
        //4. Exit
        //INPUT: 1

        //Selected Category: Fruit & Vegetables

        //Enter name of product: cucumber
        //Enter cost of one unit(£): 0.85
        //Enter quantity of items: 3

        //Product added successfully!

        //1. Add Product per Category
        //2. List Product Details
        //3. Exit

        //Enter your choice:
        //INPUT: 1

        //Please select product category:
        //1. Fruit & Vegetables
        //2. Bakery
        //3. Dairy
        //4. Exit
        //INPUT: 3

        //Selected Category: Dairy

        //Enter name of product: Milk
        //Enter cost of one unit(£): 1.67
        //Enter quantity of items: 1

        //Product added successfully!

        //1. Add Product per Category
        //2. List Product Details
        //3. Exit

        //Listing Product Details

        //Please select product category:
        //1. Fruit & Vegetables
        //2. Bakery
        //3. Dairy
        //4. All
        //5. Exit
        //INPUT: 4

        //Selected category: All
        //Total number of items: 10
        //Item names: banana, cucumber, Bread, Milk
        //Total cost of items: £14.32

        //Please select product category:
        //1. Fruit & Vegetables
        //2. Bakery
        //3. Dairy
        //4. All
        //5. Exit
        //INPUT: 2

        //Selected category: Bakery
        //Total number of items: 2
        //Item names: Bread
        //Total cost of items: £2.90

        //Please select product category:
        //1. Fruit & Vegetables
        //2. Bakery
        //3. Dairy
        //4. All
        //5. Exit
        //INPUT: 1

        //Selected category: Fruit & Vegetables
        //Total number of items: 7
        //Item names: banana, cucumber
        //Total cost of items: £9.75

        //Please select product category:
        //1. Fruit & Vegetables
        //2. Bakery
        //3. Dairy
        //4. All
        //5. Exit
        //INPUT: 3

        //Selected category: Dairy
        //Total number of items: 1
        //Item names: Milk
        //Total cost of items: £1.67
        private static bool ProductsList()
        {
            List<Category> categories = new List<Category>();
            bool inMenu = false;

            while (inMenu == false)
            {
                Console.WriteLine("\n1. Add Product per Category");
                Console.WriteLine("2. List Product Details");
                Console.WriteLine("3. Exit");

                Console.WriteLine("\nEnter your choice: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddCategory(categories);
                        break;
                    case 2:
                        CheckDetails(categories);
                        break;
                    case 3:
                        inMenu = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        break;
                }
            }

            return true;
            
        }

        private static void CharacterEncoder()
        {
            var MyMappings = BuildDictionaryMappings();

            Console.WriteLine("Enter Characters to Encode:");

            string characters = Console.ReadLine();
            string encodedCharacters = string.Empty;

            foreach (var singleCharacter in characters)
            {
                var keyExistYN = MyMappings.TryGetValue(singleCharacter.ToString(), out string result);

                if (keyExistYN)
                {
                    encodedCharacters = encodedCharacters + result + " ";
                }
            }

            Console.WriteLine("Encoded Caracters are : {0}", encodedCharacters);
            ReturnToMenu();
        }

        private static void ReturnToMenu()
        {
            Console.Write("\r\nPress Enter to return to Main Menu.");
            Console.ReadLine();
        }

        // TEST DATA:
        //Enter Characters to Encode:
        //A
        //Encoded Caracters are : 00001

        //Enter Characters to Encode:
        //AHJ
        //Encoded Caracters are : 00001 01000 01010

        //Enter Characters to Encode:
        //QWERTY
        //Encoded Caracters are : 10001 10111 00101 10010 10100 11001

        //Enter Characters to Encode:
        //RAZMO
        //Encoded Caracters are : 10010 00001 11010 01101 01111

        private static Dictionary<string, string> BuildDictionaryMappings()
        {
            Dictionary<string, string> MyMappings = new Dictionary<string, string>();

            MyMappings.Add("A", "00001");
            MyMappings.Add("B", "00010");
            MyMappings.Add("C", "00011");
            MyMappings.Add("D", "00100");
            MyMappings.Add("E", "00101");
            MyMappings.Add("F", "00110");
            MyMappings.Add("G", "00111");
            MyMappings.Add("H", "01000"); 
            MyMappings.Add("I", "01001");
            MyMappings.Add("J", "01010");
            MyMappings.Add("K", "01011");
            MyMappings.Add("L", "01100");
            MyMappings.Add("M", "01101");
            MyMappings.Add("N", "01110");
            MyMappings.Add("O", "01111");
            MyMappings.Add("P", "10000");
            MyMappings.Add("Q", "10001");
            MyMappings.Add("R", "10010");
            MyMappings.Add("S", "10011");
            MyMappings.Add("T", "10100");
            MyMappings.Add("U", "10101");
            MyMappings.Add("V", "10110");
            MyMappings.Add("W", "10111");
            MyMappings.Add("X", "11000");
            MyMappings.Add("Y", "11001");
            MyMappings.Add("Z", "11010");

            return MyMappings;
        }

        private static void AddCategory(List<Category> categories)
        {

            Console.WriteLine("\nPlease select product category:");
            Console.WriteLine("1. Fruit & Vegetables");
            Console.WriteLine("2. Bakery");
            Console.WriteLine("3. Dairy");
            Console.WriteLine("4. Exit");

            string categoryName = "";
            var categorySelection = int.TryParse(Console.ReadLine(), out int choice);
            if (categorySelection == false)
            {
                Console.WriteLine("Invalid Category, please try again.");
                return;
            }

            switch (choice)
            {
                case 1:
                    categoryName = "Fruit & Vegetables";
                    break;
                case 2:
                    categoryName = "Bakery";
                    break;
                case 3:
                    categoryName = "Dairy";
                    break;
                case 4:
                    return;
                default:
                    Console.WriteLine("Invalid choice, please try again.");
                    break;
            }

            Category selectedCategory = categories.Find(n => n.Id == choice);

            if (selectedCategory == null)
            {
                selectedCategory = new Category();
                selectedCategory.Products = new List<Product>();
                selectedCategory.Id = choice;
                selectedCategory.Name = categoryName;

                categories.Add(selectedCategory);
            }

            Console.Write("\nSelected Category: " + categoryName + "\n");

            selectedCategory.Products.Add(AddProduct());
        }

        private static Product AddProduct()
        {
            var checkAgain = false;

            string name = "";
            decimal cost = 0;
            int quantity = 0;

            while (checkAgain == false)
            {
                Console.Write("\nEnter name of product: ");
                name = Console.ReadLine();

                if (string.IsNullOrEmpty(name))
                {
                    Console.WriteLine("Invalid Entry, please try again.");
                }
                else checkAgain = true;
            }

            checkAgain = false;

            while (checkAgain == false)
            {
                Console.Write("Enter cost of one unit (£): ");
                var selection = decimal.TryParse(Console.ReadLine(), out cost);
                if (!selection)
                {
                    Console.WriteLine("Invalid Entry, please try again.");
                }
                else checkAgain = true;
            }

            checkAgain = false;
            while (checkAgain == false)
            {
                Console.Write("Enter quantity of items: ");
                var selection = int.TryParse(Console.ReadLine(), out quantity);
                if (!selection)
                {
                    Console.WriteLine("Invalid Entry, please try again.");
                }
                else checkAgain = true;
            }

            Product product = new Product(name, cost, quantity);

            Console.WriteLine("\nProduct added successfully!");

            return product;
        }

        private static void CheckDetails(List<Category> categories)
        {

            if (categories.Count == 0)
            {
                Console.WriteLine("\nNo Products created yet. Please add Product First");
                return;
            }

            Console.WriteLine("\nListing Product Details");
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\nPlease select product category:");
                Console.WriteLine("1. Fruit & Vegetables");
                Console.WriteLine("2. Bakery");
                Console.WriteLine("3. Dairy");
                Console.WriteLine("4. All");
                Console.WriteLine("5. Exit");

                var selection = int.TryParse(Console.ReadLine(), out int choice);
                if (selection == false)
                {
                    Console.WriteLine("Invalid Entry, please try again.");
                    return;
                }

                string categoryName = "All";
                string products = "";
                int totalProducts = 0;
                decimal totalCost = 0;

                Category selectedCategory = null;

                switch (choice)
                {
                    case 1:
                    case 2:
                    case 3:
                        selectedCategory = categories.Find(x => x.Id == choice);
                        categoryName = selectedCategory.Name;
                        products = string.Join(", ", selectedCategory.Products.Select(p => p.Name));
                        totalProducts = selectedCategory.Products.Sum(p => p.Quantity);
                        totalCost = selectedCategory.Products.Sum(p => p.Quantity * p.Cost);
                        break;
                    case 4:
                        foreach (var category in categories)
                        {
                            if (products == null || products == "")
                            {
                                products = products + "";
                            }
                            else
                            {
                                products = products + ", ";
                            }

                            products += string.Join(", ", category.Products.Select(p => p.Name));
                            totalProducts += category.Products.Sum(p => p.Quantity);
                            totalCost += category.Products.Sum(p => p.Quantity * p.Cost);
                        }

                        break;
                    default:
                        exit = true;
                        return;
                }

                Console.WriteLine($"\nSelected category: {categoryName}");
                Console.WriteLine($"Total number of items: {totalProducts}");
                Console.WriteLine($"Item names: {products}");
                Console.WriteLine($"Total cost of items: £{totalCost:0.00}");
            }
        }
    }

    class Product
    {
        public string Name { get; set; }
        public decimal Cost { get; set; }
        public int Quantity { get; set; }

        public Product(string name, decimal costPerUnit, int quantity)
        {
            Name = name;
            Cost = costPerUnit;
            Quantity = quantity;
        }
    }

    class Category
    {

        public int Id { get; set; }
        public string Name { get; set; }

        public List<Product> Products { get; set; }

    }    
}
