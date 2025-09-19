using System;
using LinqLib;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuerySyntaxLab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Sample01();
            Console.WriteLine();
            //Sample02();
            //Question1();
            Console.WriteLine();
            //Question2();
            Console.WriteLine();
            //Question3();
            Console.WriteLine();
            //Question4();
            Console.WriteLine();
            //Question5();
            Console.WriteLine();
            //Question67();
            Console.WriteLine();
            Question8a();
            Console.WriteLine();
            Question8b();
            Console.WriteLine();
            Question8c();
        }
        static void Sample01()
        {
            var r1 =
                from p in Person.persons
                select p;
            int counter = 1;
            foreach (var r in r1)
            {
                Console.WriteLine($"{counter++:d2}: {r}");
            }
        }
        static void Sample02()
        {
            var r1 =
                from p in Person.persons
                where p.IsFemale
                select p;
            int counter = 1;
            foreach (var r in r1)
            {
                Console.WriteLine($"{counter++:d2}: {r}");
            }
        }
        static void Question1()
        {
            var r1 =
                from p in Person.persons
                where p.Asset > 50
                select p;
            int counter = 1;
            foreach (var r in r1)
            {
                Console.WriteLine($"{counter++:d2}: {r}");
            }
        }

        static void Question2()
        {
            var r1 =
                from p in Person.persons
                where p.Country != "US"
                select p;
            int counter = 1;
            foreach (var r in r1)
            {
                Console.WriteLine($"{counter++:d2}: {r}");
            }
        }
        static void Question3()
        {
            var r1 =
                from p in Person.persons
                where p.IsFemale && p.Country == "India"
                select p.Name;
            int counter = 1;
            foreach (var r in r1)
            {
                Console.WriteLine($"{counter++:d2}: {r}");
            }
        }
        static void Question4()
        {
            var r1 =
                from p in Person.persons
                where p.Name.Split()[0].Length < 5
                select p.Name;
            int counter = 1;
            foreach (var r in r1)
            {
                Console.WriteLine($"{counter++:d2}: {r}");
            }
        }
        static void Question5()
        {
            var r1 =
                from p in Person.persons
                orderby p.Asset
                select new { p.Name, p.Asset };
            int counter = 1;
            foreach (var r in r1)
            {
                Console.WriteLine($"{counter++:d2}: {r.Name}, {r.Asset}");
            }
        }
        static void Question67()
        {
            var r1 =
                from p in Person.persons
                group p by p.Country into g
                orderby g.Key
                select g;

            int counter = 1;
            foreach (var group in r1)
            {
                Console.WriteLine($"{counter++:d2}: Country: {group.Key}");
                foreach (var person in group)
                {
                    Console.WriteLine($"    {person.Name}");
                }
            }
        }
        static void Question8a()
        {
            var r1 =
                from p in Person.persons
                orderby p.Asset descending
                select new { p.Name, p.Asset };
            int counter = 1;
            foreach (var r in r1)
            {
                Console.WriteLine($"{counter++:d2}: {r}");
            }
        }
        static void Question8b()
        {
            var r1 =
                from p in Person.persons
                orderby p.Age, p.Asset, p.Country, p.IsFemale, p.Name
                select new { p.Name, p.Asset };
            int counter = 1;
            foreach (var r in r1)
            {
                Console.WriteLine($"{counter++:d2}: {r.Name}, {r.Asset}");
            }
        }
        static void Question8c()
        {
            var allasset = Person.persons.Sum(p => p.Asset);
            Console.WriteLine($"The total asste is {allasset:c}B");
        }
    }
}

