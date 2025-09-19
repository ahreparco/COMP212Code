using System;
namespace DelegateDemo
{
    delegate void ZackDelegate(); // step2 declare the dalegate
    internal class Class1
    {
        static void Main(string[] args)
        {
            ZackDelegate zack = Picasso; // step3 initialize the delegate
            zack(); //step4 invoke the delegate

            ZackDelegate carlos = AnotherClass.Carlos;
            ZackDelegate aidan = AnotherClass.Aidan;
            ZackDelegate all = zack + carlos + aidan;
            all?.Invoke(); // invoke if not null
        }
        static void Picasso() // step1 code the method
        {
            Console.WriteLine("Done by Picasso");
        }
    }

    class AnotherClass
    {
        public static void Carlos()
        {
            Console.WriteLine("Done by Carlos");
        }
        public static void Aidan()
        {
            Console.WriteLine("Done by Aidan");
        }
    }
}
