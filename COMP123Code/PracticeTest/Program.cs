using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PracticeTest
{
    internal class Program
    {
        public delegate void NotificationDelegate(object obj);

        // 2. Generic Inventory class modified to include delegate notifications.
        public class Inventory<T>
        {
            List<T> _list = new List<T>();

            // Public delegate fields for add and remove notifications.
            public NotificationDelegate OnAdd;
            public NotificationDelegate OnRemove;

            public void Add(T item)
            {
                _list.Add(item);
                // 3. Invoke the OnAdd delegate if it has subscribers.
                OnAdd?.Invoke(item);
            }

            public void Remove(T item)
            {
                _list.Remove(item);
                // 3. Invoke the OnRemove delegate if it has subscribers.
                OnRemove?.Invoke(item);
            }
        }
        static void Main(string[] args)
        {

        }
        public static void Q1()
        {
            int counter = 1;
            HashSet<string> fruitName = new HashSet<string>();
            foreach (Fruit fruit in Fruit.fruits)
            {
                fruitName.Add(fruit.Name);
            }
            foreach (string name in fruitName)
            {
                Console.WriteLine($"{counter}: {name}");
                counter++;
            }
        }

        public static void Q3()
        {
            Dictionary<string, List<string>> countryFruitDict = new Dictionary<string, List<string>>();
            foreach (Fruit fruit in Fruit.fruits)
            {
                // Check if the country (Origin) key exists
                if (countryFruitDict.ContainsKey(fruit.Origin))
                    countryFruitDict[fruit.Origin].Add(fruit.Name);
                else
                    countryFruitDict[fruit.Origin] = new List<string> { fruit.Name };
            }
            Console.WriteLine("Task 3: Dictionary");
            int counter = 1;
            foreach (var kvp in countryFruitDict)
            {
                Console.WriteLine($"{counter}. {kvp.Key}: {string.Join(", ", kvp.Value)}");
                counter++;
            }
            Console.WriteLine();
        }

        public static void Q5()
        {
            List<List<string>> listOfFruitDetails = new List<List<string>>();
            foreach (var fruit in Fruit.fruits)
            {
                List<string> fruitDetails = new List<string> { fruit.Name, fruit.Origin };
                listOfFruitDetails.Add(fruitDetails);
            }
            Console.WriteLine("Task 5: List of Lists (Fruit Details)");
            int counter = 1;
            foreach (var detail in listOfFruitDetails)
            {
                Console.WriteLine($"{counter}. {string.Join(" - ", detail)}");
                counter++;
            }
            Console.WriteLine();
        }

        public static void Q6()
        {
            Inventory<string> inventory = new Inventory<string>();

            // Test harness: assign lambda expressions to the delegate fields.
            inventory.OnAdd += (object obj) => Console.WriteLine($"{obj as string} was added");
            inventory.OnRemove += (object obj) => Console.WriteLine($"{obj as string} was removed");

            // Invoke the methods to produce the output.
            inventory.Add("Apple");
            inventory.Add("Cherry");
            inventory.Remove("Apple");

            Console.WriteLine();
        }

        public static void Q7()
        {
            // LINQ query: select fruits with a Name length less than 5 characters.
            var shortNameFruits = from fruit in Fruit.fruits
                                  where fruit.Name.Length < 5
                                  select fruit;
            Console.WriteLine("Question 3, Task 1: Fruits with Name Length < 5:");
            int counter = 1;
            foreach (var fruit in shortNameFruits)
            {
                Console.WriteLine($"{counter}. {fruit.Name} ({fruit.Origin})");
                counter++;
            }
            Console.WriteLine();
        }
        public static void Q8()
        {
            // LINQ query: select fruit Name and Price only, ordered by Name.
            var nameAndPriceQuery = from fruit in Fruit.fruits
                                    orderby fruit.Name
                                    select new { fruit.Name, fruit.Price };
            Console.WriteLine("Question 3, Task 2: Fruit Name and Price ordered by Name:");
            int counter = 1;
            foreach (var item in nameAndPriceQuery)
            {
                Console.WriteLine($"{counter}. {item.Name} - {item.Price:c}");
                counter++;
            }
            Console.WriteLine();
        }
        public static void Q9()
        {
            // LINQ query: Group fruits by Origin and only select groups with more than 2 fruits.
            var groupedFruits = from fruit in Fruit.fruits
                                group fruit by fruit.Origin into fruitGroup
                                where fruitGroup.Count() > 2
                                select fruitGroup;
            Console.WriteLine("Question 3, Task 3: Groups (by Origin) with more than 2 fruits:");
            int counter = 1;
            foreach (var group in groupedFruits)
            {
                Console.WriteLine($"{counter}. Origin: {group.Key}");
                foreach (var fruit in group)
                {
                    Console.WriteLine($"    - {fruit.Name}");
                }
                counter++;
            }
        }
    }
    public class Fruit
    {
        public string Name { get; set; }
        public string Origin { get; set; }
        public double Price { get; set; }
        public override string ToString()
        {
            return $"{Name} @{Price:c} ({Origin.Substring(0, 2).ToUpper()})";
        }
        public static List<Fruit> fruits = new List<Fruit>()
        {
            new Fruit(){ Name="Banana", Origin="Guyana", Price=1.23},
            new Fruit(){ Name="Plaintain", Origin="Guyana", Price=2.82},
            new Fruit(){ Name="Mango", Origin="Guyana", Price=5.62},
            new Fruit(){ Name="Cashew", Origin="Guyana", Price=3.57},
            new Fruit(){ Name="Kiwi", Origin="New Zeeland", Price=2.30},
            new Fruit(){ Name="Apple", Origin="New Zeeland", Price=1.54},
            new Fruit(){ Name="Avocado", Origin="New Zeeland", Price=1.66},
            new Fruit(){ Name="Cherry", Origin="New Zeeland", Price=4.25},
            new Fruit(){ Name="Banana", Origin="Ecuador", Price=0.25},
            new Fruit(){ Name="Persimmon", Origin="Spain", Price=2.36 },
            new Fruit(){ Name="Orange", Origin="Spain", Price=1.25 },
            new Fruit(){ Name="Mandarin", Origin="Spain", Price=1.54 },
            new Fruit(){ Name="Blueberry", Origin="Canada", Price=1.29 },
            new Fruit(){ Name="Strawberry", Origin="Russia", Price=0.45 },
            new Fruit(){ Name="Persimmon", Origin="Israel", Price=1.36 },
            new Fruit(){ Name="Dates", Origin="Israel", Price=0.19 },
            new Fruit(){ Name="Pomegranates", Origin="Israel", Price=0.45 },
            new Fruit(){ Name="Dragon Fruit", Origin="China", Price=3.45},
            new Fruit(){ Name="Apple", Origin="China", Price=1.36 },
            new Fruit(){ Name="Pear", Origin="China", Price=2.18 },
            new Fruit(){ Name="Pomelo", Origin="China", Price=0.45 },
            new Fruit(){ Name="Cherry", Origin="China", Price=4.49 },
            new Fruit(){ Name="Mandarin", Origin="China", Price=1.45 },
            new Fruit(){ Name="Figs", Origin="Chile", Price=1.36 },
            new Fruit(){ Name="Avocado", Origin="Chile", Price=1.19 },
            new Fruit(){ Name="Blueberry", Origin="Chile", Price=0.19 },
            new Fruit(){ Name="Cherry", Origin="Chile", Price=0.45 },
            new Fruit(){ Name="Grape", Origin="Chile", Price=1.19 },
            new Fruit(){ Name="Plum", Origin="Chile", Price=0.19 },
            new Fruit(){ Name="Pineapple", Origin="Guatemala", Price=1.36 },
            new Fruit(){ Name="Banana", Origin="Guatemala", Price=0.19 },
            new Fruit(){ Name="Papaya", Origin="Guatemala", Price=0.45 },
            new Fruit(){ Name="Lemon", Origin="Mexico", Price=2.56},
            new Fruit(){ Name="Tomato", Origin="Mexico", Price=2.56},
            new Fruit(){ Name="Blueberry", Origin="Mexico", Price=2.56},
            new Fruit(){ Name="Avocado", Origin="Mexico", Price=0.45 }
        };
    }
}
