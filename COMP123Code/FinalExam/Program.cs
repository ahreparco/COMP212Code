using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalExam
{
    public delegate string GreeterDelegate(string name);

    internal class Program
    {
        static void Main(string[] args)
        {
            int counter = 1;
            //Question 1
            HashSet<Element> element = new HashSet<Element>();
            foreach (var list in Element.GetDictionary())
            {
                foreach (Element e in list.Value)
                {
                    element.Add(e);
                }
            }
            foreach (var output in element)
            {
                Console.WriteLine($"{counter,3}. {output}");
                counter++;
            }

            //Question 2
            Console.WriteLine("USing Delegate");

            GreeterDelegate name = Greeter.Ilia;
            GreeterDelegate name2 = Greeter.Narendra;
            GreeterDelegate name3 = Greeter.Arben;
            GreeterDelegate name4 = Greeter.Mehrdad;

            Greeter.Greet(name, "Ilia");
            Greeter.Greet(name2, "Narendra");
            Greeter.Greet(name3, "Arben");
            Greeter.Greet(name4, "Mehrdad");
            Console.WriteLine();

            //Question 3
            var r1 = House.List
                .Max(q => q.Worth);
            r1 *= 1000;
            Console.WriteLine($"The most expensive house is worth {r1:c}");
            Console.WriteLine();

            Console.WriteLine("Names of all the ownwes");
            var r2 =
                from h in House.List
                select h.Owner;
            counter = 1;
            foreach (var r in r2)
            {
                Console.WriteLine($"{counter++:d2}: {r}");
            }
            Console.WriteLine();

            Console.WriteLine("Names of all the Owners and the House");
            var r3 =
                from h in House.List
                select new { h.Name, h.Owner };
            counter = 1;
            foreach (var r in r3)
            {
                Console.WriteLine($"{counter++:d2}: {r}");
            }
            Console.WriteLine();

            Console.WriteLine("Houses order by country and then city in reverse order");
            var r4 =
                from h in House.List
                orderby h.Country, h.City
                select h;
            counter = 1;
            foreach (var r in r4)
            {
                Console.WriteLine($"{counter++:d2}: {r}");
            }
            Console.WriteLine();

            Console.WriteLine("Houses grouped by Countries");
            var r5 =
                from h in House.List
                group h by h.Country into g
                orderby g.Key
                select g;

            counter = 1;
            foreach (var group in r5)
            {
                Console.WriteLine($"{counter}: houses in {group}");
                foreach (var house in group)
                {
                    Console.WriteLine($"{counter}: {house}");
                }
            }
        }
    }
    class Greeter
    {
        public static string Greet(GreeterDelegate greeter, string name)
        {
            return greeter(name);
        }
        public static string Ilia(string name)
        {
            return "Namaste Ilia";
        }
        public static string Narendra(string name)
        {
            return "Bonjour Narendra";
        }
        public static string Arben(string name)
        {
            return "Aloha Arben";
        }
        public static string Mehrdad(string name)
        {
            return "Hola Mehrdad";
        }
    }
    public class Element
    {
        public string Name { get; set; }
        public string Symbol { get; set; }
        public int Proton { get; set; }
        public int Neutron { get; set; }
        public double Weight { get; set; }
        public Element(string name, int proton, int neutron, double weight, string symbol)
        {
            Name = name; Symbol = symbol; Proton = proton;
            Neutron = neutron; Weight = weight;
        }
        public override string ToString()
        => $"{Symbol,-3}{Name,-13} {Proton,-3} {Neutron,-3} {Weight:F2}";
        public static Dictionary<string, List<Element>> GetDictionary()
        => new Dictionary<string, List<Element>>
        {
            {"alkali metals", new List<Element>{
                new Element("Lithium", 3, 4, 6.941, "Li"),
                new Element("Sodium", 11, 12, 22.9897, "Na"),
                new Element("Potassium", 19, 20, 39.0983, "K")
            }
                },
            {"alkaline earth metals", new List<Element>{
                new Element("Beryllium", 4, 5, 9.0122, "Be"),
                new Element("Magnesium", 12, 12, 24.305, "Mg")
            }
                },
            {"halogen gases", new List<Element>{
                new Element("Flourine", 9, 10, 18.9984, "F"),
                new Element("Chlorine", 17, 18, 35.453, "Cl"),
                new Element("Bromine", 35, 45, 79.904, "Br"),
                new Element("Iodine", 53, 74, 126.9045, "I")
            }
                },
            {"noble gases", new List<Element>{
                new Element("Helium", 2, 2, 4.0026, "He"),
                new Element("Neon", 10, 10, 20.1797, "Ne"),
                new Element("Argon", 18, 22, 39.948, "Ar")
            }
                }
        };
    }
    class House
    {
        public string Name { get; }
        public double Worth { get; }
        public int Size { get; }
        public string Country { get; }
        public string Owner { get; }
        public string City { get; }
        public House(string name, int size, double worth,
        string owner, string city, string country)
        {
            Name = name; Worth = worth; Size = size;
            Country = country; Owner = owner; City = city;
        }
        public override string ToString()
        => $"{Name} ({Owner}) {City} {Country} {Worth} {Size}";
        public static List<House> List
        {
            get
            => new List<House>
            {
                    new House("18-19 Kensington Gardens", 128, 55_000, "Lakshmi Mittal", "London", "UK"),
                    new House("Palazzo di Amore", 195, 53_000, "Jeff Green", "California", "US"),
                    new House("Ellison Estate", 200, 80_000,"Larry Ellison","California","US"),
                    new House("Four Fairfield Pond", 248, 110_000, "Ira Renner", "NYC", "US"),
                    new House("The Odeon Tower Penthouse", 330, 35_000, "Groupe Marzocco", "Monaco", "France"),
                    new House("Les Palais Bulles", 390, 13_000, "Pierre Cardin", "Cannes", "France"),
                    new House("Villa Les Cèdres", 450, 18_000, "Davide Campari-Milano SpA", "Frence Riviera", "France"),
                    new House("Villa Leopolda", 750,80_000, "Lily Safra", "Villefranche-sur-Mer", "France"),
                    new House("Antilla", 1_000, 400_000, "Mukesh Ambani", "Mumbai", "India"),
                    new House("Buckingham Palace", 2_900, 828_000, "Queen", "London", "UK"),
                    new House("Le Palais Royal", 159, 60_000, "Robert Pereira", "Florida", "US"),
                    new House("Villa Firenze", 165, 30_000, "Tony Nicastro", "California", "US"),
                    new House("Hearst Castle", 191, 90_000, "William Hearst", "California", "US"),
                    new House("Xanadu 2.0",125, 66_000, "Bill Gates", "Washington DC", "US")
            };
        }
    }
}
