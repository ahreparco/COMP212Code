using System;

namespace DingpeiC_301450285_Lab6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = "Dean Bart Luke Olaf Tess Sara Vida Sean Rita Hana Arya Curt Eden Fred Gina West Jack Kate Zuri Dave Toni Ruth Vera Brad Theo Xena Mark Neal Nick".Split();
            string[] pets = "dog cat gecko hamster chinchilla rabbit turtle snake newt hedgehog parrot buggie ferret gerbil mouse".Split();
            char[] letters = "dog cat hamster rabbit parrot buggie gerbil".ToCharArray();

            Name(names);
            Console.WriteLine();
            Array.Reverse(names);
            for (int i = 0; i < names.Length; i++)
            {
                Console.Write($"{names[i]} ");
            }
            Console.WriteLine();
            Array.Sort(names);
            for (int i = 0; i < names.Length; i++)
            {
                Console.Write($"{names[i]} ");
            }
            Console.WriteLine();
            int nick = Array.BinarySearch(names, "Nick");
            Console.WriteLine(nick);

            Name1(letters);
            Console.WriteLine();
            Array.Reverse(letters);
            for (int i = 0; i < letters.Length; i++)
            {
                Console.Write($"{letters[i]} ");
            }
            Console.WriteLine();
            Array.Sort(letters);
            for (int i = 0; i < letters.Length; i++)
            {
                Console.Write($"{letters[i]} ");
            }
            Console.WriteLine();

            RandomName(5);
            RandomName(7);
            RandomName(10);
            RandomName1(10,4);
        }

        public static void Name(string[] x)
        {
            //print the request array
            for (int i = 0; i < x.Length; i++)
            {
                Console.Write($"{x[i]} ");
            }
        }

        public static void Name1(char[] x)
        {
            //print the request array
            for (int i = 0; i < x.Length; i++)
            {
                Console.Write($"{x[i]} ");
            }
        }

        public static void RandomName(int x)
        {
            Random random = new Random();
            //print the request number of letters
            for (int i = 0;i < x;i++)
            {
                //generate a random letter (between 'a' and 'z')
                char randomLettter = (char)random.Next('a', 'z' + 1);
                //print the random Letter
                Console.Write(randomLettter);
            }
            Console.WriteLine();
        }

        public static void RandomName1(int y, int x)
        {
            //initialize random object
            Random random = new Random();
            //initialize with y words
            string[] randomWords = new string[y];
            //temporary string to hold each word
            string term;  

            //generate y random words, each of length x
            for (int i = 0; i < y; i++)
            {
                //start with an empty string for each word
                term = "";

                for (int j = 0; j < x; j++)
                {
                    //generate a random letter (between 'a' and 'z')
                    char randomLetter = (char)random.Next('a', 'z' + 1);
                    //append the letter to the word
                    term += randomLetter.ToString();
                }

                //store the generated word in the array
                randomWords[i] = term;
            }

            //print all the random words
            for (int i = 0; i < y; i++)
            {
                Console.Write($"{randomWords[i]} ");
            }
            Console.WriteLine();
        }
    }
}
