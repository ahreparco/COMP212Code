using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Reflection.Emit;
using System.Xml.Linq;
using System;

namespace Project5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] input;
            int[] result;
            string paragraph;

            Console.WriteLine("Last digit frequencies");
            input = GenerateRandomIntArray(20, 100);

            DisplayIntArray(input);
            Console.WriteLine();
            DisplayIntArray(CalculateLastDigitFrequencies(input));
            Console.WriteLine();

            Console.WriteLine("Letter frequencies");
            paragraph = "Knew to knew his deem would shades the more himnot amiss sooth friend albions had shades basked low pillared losel it change feels seraphs yet are know scarce soul lone";
            result = LetterFrequency(paragraph.ToLower());
            for (int i = 0; i < 26; i++)
            {
                Console.WriteLine($"{(char)(i + 'a')}:{result[i]}");
            }
        }

        //Dingpei Chen 301450285
        //1.Write a method with header static void DisplayIntArray(int[] numbers).
        //The first argument is an array of ints. There is no return value.
        //This method displays all the elements of the argument on a single line.
        //Each item will occupy three columns.
        static void DisplayIntArray(int[] numbers)
        {
            //print the elements in the array
            foreach (int number in numbers)
            {
                Console.Write($"{number,3}");
            }
        }

        //Dingpei Chen 301450285
        //2.Write a method GenerateRandomIntArray(int numberOfItems, int largestValue).
        //The first argument is an int indicating the number of elements that will be present in the return array.
        //The second argument is an int representing the largest item in the array.
        //The returned value is an array of integers. This method does the following:
        //  a.Declare and initialized a variable of type Random(Random generator = new Random();)
        //  b.Declare an array of type int (you may call it result)
        //  c.Allocate storage for the correct number of items
        //  d.Using your favorite looping statement, assign a random integer to each element of the array (result[i] = generator.Next(largestValue);)
        static int[] GenerateRandomIntArray(int numberOfItems, int largestValue)
        {
            //Number of random numbers to generate (numberOfItems) and the upper limit for random values (largestValue).
            Random generator = new Random();

            //Initialize an array result to hold the random numbers.
            int[] result = new int[numberOfItems];

            //Loop through each index i from 0 to numberOfItems - 1.
            for (int i = 0; i < numberOfItems; i++)
            {
                //Generate a random number less than largestValue and assign it to result[i].
                result[i] = generator.Next(largestValue);
            }

            //Return result, an array of numberOfItems random integers less than largestValue.
            return result;
        }

        //Dingpei Chen 301450285
        //3.Write a method CalculateLastDigitFrequencies(…). The argument is an int array.
        //The returned value is an array of 10 integers.
        //The elements of the return array will be a count of the frequencies of the items in the argument.
        //The first element of the returned array represents the number with last digit of 0’s in the argument,
        //the second element indicates the number with last digit of 1’s in the argument and
        //the third element will indicate the number with last digit of 2’s in the argument.
        //The method will create an int array of 10 elements (call this the result).
        //Each item of the argument is examined, and the appropriate element of the result array is incremented.
        static int[] CalculateLastDigitFrequencies(int[] x)
        {
            // Initialize an array y to store the frequency counts of last digits (0-9).
            int[] y = new int[10];

            // Loop through the input array x.
            for (int i = 0; i < 20; i++)
            {
                // Check each digit from 0 to 9 to match the last digit of x[i].
                for (int j = 0; j < 10; j++)
                {
                    // If the last digit of x[i] matches j
                    if (x[i] % 10 == j)
                    {
                        //increment y[j] by 1.
                        y[j]++;
                        break;
                    }
                }
            }

            // Return the array y containing the frequencies of last digits.
            return y;

        }

        //Mohamed Abdulkadir 301469737
        /*4.Write a method that takes a string and return a distribution of the letter in the string.
         * A distribution can be an array of the letter frequencies.
         * The input string will only have letters A to Z and a to z.
         */

        public static int[] LetterFrequency(string input)
        {
            // Create an array to store the frequency of each letter from 'a' to 'z'
            int[] letterFrequency = new int[26];

            // Loop through each character in the input string
            for (int i = 0; i < input.Length; i++)
            {
                for (int j = 0; j < 26; j++)
                {
                    if (input[i] == j + 97)
                    {
                        letterFrequency[j]++;
                        break;
                    }
                }
            }

            // Return the letter frequencies
            return letterFrequency;
        }
    }
}