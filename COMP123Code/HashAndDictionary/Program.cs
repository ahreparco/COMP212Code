using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HashAndDictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hashdemo();
            Dictionarydemo();
        }
        static void Hashdemo()
        {
            //create empty hashset
            HashSet<int> set = new HashSet<int>();
            //create a hashset with items
            int[] numbers = { 1, 2, 3, 4, 5, 6 };
            set = new HashSet<int>(numbers);
            //print the set
            foreach (int i in set)
            {
                Console.Write($"{i}, ");
            }
            Console.WriteLine($"\n{string.Join(", ", set)}");
            int number = 9;
            Console.WriteLine($"{number} is {(set.Contains(number) ? "" : "not")} in the set");

            number = 10;
            Console.WriteLine($"{number} is {(set.Contains(number) ? "" : "not")} in the set");

            number = 11;
            set.Add(number);
            Console.WriteLine($"Adding {number} to the collection");
            Console.WriteLine($"The collection is now contain {set.Count} items");

            number = 1;
            set.Remove(number);
            Console.WriteLine($"Removing {number} in the collection");
            Console.WriteLine($"The collection is now contain {set.Count} items");

            Console.WriteLine("The final collection");
            Console.WriteLine($"{string.Join(", ", set)}");
        }
        static void Dictionarydemo()
        {
            Dictionary<int, string> courses = new Dictionary<int, string>();
            //add some pairs
            courses.Add(123, "Programming2");
            courses.Add(125, "Client-side Java");
            courses.Add(122, "Database");
            courses.Add(225, "Software Requirement Engineering");

            //print the pairs
            Console.WriteLine($"{string.Join("\n", courses)}");
            //print only the keys
            Console.WriteLine($"{string.Join("\n", courses.Keys)}");
            //print only the value
            Console.WriteLine($"{string.Join("\n", courses.Values)}");

            int key = 301;
            Console.WriteLine($"{key} is {(courses.ContainsKey(key) ? "" : "not")} in the key");

            //another way of adding a value
            courses[key] = "Linux Operating";
            Console.WriteLine($"there are {courses.Count} pairs in the collection");

            Console.WriteLine($"Removing key {key}");
            courses.Remove(key);
            Console.WriteLine($"there are {courses.Count} pairs in the collection");
            Console.WriteLine($"{string.Join("\n", courses)}");

            key = 123;
            Console.WriteLine($"{courses[key]} correponds to the key {key}");
        }
    }
}