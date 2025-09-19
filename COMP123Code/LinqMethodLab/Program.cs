using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LinqLib;

namespace LinqMethodLab
{
    internal class Program
        {
        static void Main(string[] args)
        {
            PetOwner magnus = new PetOwner { FirstName = "Magnus", LastName = "Hedlund" };
            PetOwner terry = new PetOwner { FirstName = "Terry", LastName = "Adams" };
            PetOwner charlotte = new PetOwner { FirstName = "Charlotte", LastName = "Weiss" };
            PetOwner arlene = new PetOwner { FirstName = "Arlene", LastName = "Huff" }; //does not have a pet
            PetOwner narendra = new PetOwner { FirstName = "Narendra", LastName = "Pershad" };
            Pet barley = new Pet { Name = "Barley", Owner = terry };
            Pet boots = new Pet { Name = "Boots", Owner = terry };
            Pet whiskers = new Pet { Name = "Whiskers", Owner = charlotte };
            Pet bluemoon = new Pet { Name = "Blue Moon", Owner = narendra }; //owner is not in collection
            Pet daisy = new Pet { Name = "Daisy", Owner = magnus };
            // Create two lists.
            List<PetOwner> people = new List<PetOwner> { magnus, terry, charlotte, arlene };
            List<Pet> pets = new List<Pet> { barley, boots, whiskers, bluemoon, daisy };

            //Cross join.
            //The result type is IEnumerable<{FirstName, Name}>
            var CJoin = from p in people
                        from pet in pets
                        select new { p.FirstName, pet.Name };
            Console.WriteLine("\n\nCross Join.");
            foreach (var item in CJoin)
                Console.WriteLine($"{item.FirstName + ":",-15}{item.Name}");

            //Inner join.
            //The result type is IEnumerable<{FirstName, Name}>
            var IJoin = from p in people
                        join pet in pets
                        on p equals pet.Owner
                        select new { p.FirstName, pet.Name };
            Console.WriteLine("\n\nInner join.");
            foreach (var item in IJoin)
                Console.WriteLine($"{item.FirstName + ":",-15}{item.Name}");

            //left outer join.
            //The result type is IEnumerable<{FirstName, Name}>
            var LJoin = from p in people
                        join pet in pets
                        on p equals pet.Owner
                        into a
                        from b in a.DefaultIfEmpty(new Pet())
                        select new { p.FirstName, b.Name };
            Console.WriteLine("\n\nLeft outer join.");
            foreach (var item in LJoin)
                Console.WriteLine($"{item.FirstName + ":",-15}{item.Name}");

            //Right outer join.
            //The result type is IEnumerable<{FirstName, Name}>
            var RJoin = from pet in pets
                        join p in people
                        on pet.Owner equals p into joinPeoplePet
                        from peep in joinPeoplePet.DefaultIfEmpty(new PetOwner())
                        select new { pet.Name, peep.FirstName };
            Console.WriteLine("\n\nRight outer join.");
            foreach (var item in RJoin)
                Console.WriteLine($"{item.FirstName + ":",-15}{item.Name}");

            //Method syntax
            //selects all data. The result type is IEnumerable<Person>
            var r1 = Person.persons.Select(p => p);
            //filters only female
            r1 = Person.persons.Where(p => p.IsFemale);
            //filters where the value is more than its position
            //the first argument in the lambda expression is the loop variable
            //the second argument in the lambda expression is the position in the collection
            int[] numbers = { 2, 3, 1, 4, 5 };
            var r7 = numbers.Where((x, index) => x > index);
            //ordering by country
            r1 = Person.persons.OrderBy(p => p.Country);
            //order by country in descending order
            r1 = Person.persons.OrderByDescending(p => p.Country);
            //ordering by country and then by age
            //You may chain more ThenBy() at the end of the query below
            r1 = Person.persons.OrderBy(p => p.Country).ThenBy(p => p.Age);

            //Grouping
            //grouping according to age buckets
            var r6 = Person.persons.GroupBy(p => p.Age / 10);
            //Group according to country and then sort by that value.
            //Result type is IOrderedEnumerable<IGrouping<string, Person>>
            var r5 = Person.persons.GroupBy(p => p.Country).OrderBy(g => g.Key);

            //Projection
            int[] numbers2 = { 2, 3, 4, 5 };
            //the following returns a query of type IEnumerable<a>
            var r3 = numbers2.Select(x => new { Radius = x, Area = Math.PI * x * x });

            //Set Operators
            string[] first = "a b b c d c".Split();
            string[] second = "a b c e".Split();
            string[] third = "a c d e".Split();
            var query = first.Distinct();
            query = second.Except(third);
            query = first.Concat(second).Concat(third);
            query = first.Intersect(second).Concat(second.Intersect(third));

            //Aggregate Operators
            string[] words = "the quick brown fox jumps over the lazy dog".Split();
            //the lambda expression takes two argument,
            //the accumulator and the next item in the collection and returns a string
            string reversed = words.Aggregate((sentence, item) => item + " " + sentence);
        }
        static void Sample01()
        {
            var r1 = Person.persons
                .Select((p, index) => new { index, p });
            //.Where(p => !p.IsFemale)
            //.OrderBy(q => q.Asset)
            //.Sum(q => q.Asset);
            //Select(r => new { r.Name, r.Asset, r.IsFemale });
            Console.WriteLine(r1);
            int counter = 1;
            foreach (var r in r1)
            {
                Console.WriteLine($"{counter++:d2}: {r}");
            }
        }
        static void Sample02()
        {
            var r1 = "Mary has a little lamb".Split()
                .Aggregate((p, word) =>
                word.Count(c => "aeiou".Contains(c)) < word.Count(c => "aeiou".Contains(c)) ? p : word);
            foreach (var w in "Mary has a little lamb".Split())
            {
                Console.WriteLine(CountVowel(w));
            }
        }

        static int CountVowel(string word)
            => word.Count(c => "aeiou".Contains(c));

    }
}
