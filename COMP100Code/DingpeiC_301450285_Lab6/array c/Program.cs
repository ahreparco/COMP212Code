using System;

namespace array_c
{
    internal class Program
    {
        static Random rand = new Random();
        static void Main(string[] args)
        {
            char[] letters = "the quick brown fox jumps over the lazy dog".ToCharArray();
            int[] numbers = { 0, 2, 3, 5, 7, 1, 1, 2, 5, 6, 7, 2, 5, 2 };
            string[] poem = "mary had a little lamb its fleece was white as snow".Split();

            Q1(letters);
            Q2(numbers);
            Q3(poem);

            Q1(letters);
            Array.Reverse(letters);
            Q1(letters);

            Q3(poem);
            Array.Sort(poem);
            Q3(poem);

            Q2(numbers);
            Console.WriteLine(Array.BinarySearch(numbers, 3));
            Array.Sort(numbers);
            Q2(numbers);
            Console.WriteLine(Array.BinarySearch(numbers, 3));

            Q7(10);
            Q8(5);
            Q9(5);
        }
        public static void Q1(char[] x)
        {
            //print the request array
            foreach (char y in x )
            {
                Console.Write($"{y} ");
            }
            Console.WriteLine();
        }

        public static void Q2(int[] x)
        {
            //print the request array
            foreach (int y in x)
            {
                Console.Write($"{y} ");
            }
            Console.WriteLine();
        }
        public static void Q3(string[] x)
        {
            //print the request array
            foreach (string y in x)
            {
                Console.Write($"{y} ");
            }
            Console.WriteLine();
        }

        public static void Q7(int x)
        {
            //declare an int array
            int [] randomWords = new int [x];
            for (int i = 0; i < x; i++)
            {
                //prompt and get number for each term
                Console.WriteLine($"Enter the value for term {i}");
                randomWords[i] = Convert.ToInt32(Console.ReadLine());
            }

            //print the int array
            for (int i = 0; i < x; i++)
            {
                Console.Write($"{randomWords[i]} ");
            }
            Console.WriteLine();
        }

        public static void Q8(int x)
        {
            //declare an int array
            int[] randomNum = new int[x];
            for (int i = 0; i < x; i++)
            {
                //generate a random number (between 100 and 200)
                int randomnumber = rand.Next(100, 200);
                //get the number and assign it the the corresponding term
                randomNum[i] = randomnumber;
            }

            //print the array
            for (int i = 0; i < x; i++)
            {
                Console.Write($"{randomNum[i]} ");
            }
            Console.WriteLine();
        }

        public static void Q9(int x)
        {
            char[] randomLetters = new char[x];
            for (int i = 0; i < x; i++)
            {
                //generate a random letter (between 'A' and 'Z')
                char randomLetter = (char)rand.Next('A', 'Z' + 1);
                //get the character and assign it the the corresponding term
                randomLetters[i] = randomLetter;
            }

            //print the array
            for (int i = 0; i < x; i++)
            {
                Console.Write($"{randomLetters[i]} ");
            }
        }
    }
}
