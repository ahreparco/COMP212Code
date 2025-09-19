using System;
namespace GenericTypeMethod
{
    internal class Program
    {
        static void Add(double a, double b) => Console.Write(a + b);
        static void Main(string[] args)
        {
            Add(1, 4);
            Add(2.1, 5);

            int[] tmp = MakeArray(50);
            Console.WriteLine($"{string.Join(", ", tmp)}");
            Console.WriteLine($"{string.Join(", ", MakeArray("Hello"))}");
        }

        static T[] MakeArray<T>(T value)
        {
            T[] result = new T[10];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = value;
            }
            return result;
        }
    }
}
