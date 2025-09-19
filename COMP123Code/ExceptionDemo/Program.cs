using System;
namespace ExceptionDemo
{
    internal class Program
    {
        static int Divide(int a, int b) => a / b;
        static void DivisionNotHandling()
        {
            try
            {
                Divide(1, 0);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

        }

        class StudentException : Exception
        {
            public StudentException(string reason) : base(reason) { }
            static void Main(string[] args)
            {
                DivisionNotHandling();
                Console.WriteLine("enter your name: ");
                string name = Console.ReadLine();
                try
                {
                    if (name.ToLower() == "praise")
                    {
                        throw new StudentException("Student is in the list");
                    }
                }
                catch (Exception se)
                {
                    Console.WriteLine(se.Message);
                }
            }
        }
    }
}
