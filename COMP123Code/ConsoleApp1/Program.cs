using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace ConsoleApp1
{
    internal class Program
    {
        public static Stack<int> numStack = new Stack<int>();
        public static Queue<int> numqueue = new Queue<int>();
        static void Main(string[] args)
        {
            numStack.Push(1);
            numStack.Push(2);
            numStack.Push(3);

            foreach (int i in numStack)
            {
                Console.WriteLine(i);
                Thread.Sleep(1000);
            }


        }
    }
}
