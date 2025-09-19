namespace DingpeiC_301450285_Lab7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //input
            int a;
            int b;

            //process
            //promt and get the input the number of books checked out
            Console.WriteLine("Input the number of books checked out.");
            a = Convert.ToInt32(Console.ReadLine());
            //promt and get the number of days they are overdue
            Console.WriteLine("Input the number of days they are overdue.");
            b = Convert.ToInt32(Console.ReadLine());
            //assign the value from the method to variable fine
            double fine = FineForOverdueBooks(a, b);

            //display
            Console.WriteLine($"The total fine is {fine:c}");
        }

        public static double FineForOverdueBooks(int a, int b)
        {
            //output
            double fine = 0;

            //if b is less or equals than 7 do the following loop
            if (b <= 7)
            {
                //run b times of the loop
                for (int i = 0; i < b; i++)
                {
                    //update fine by 0.1
                    fine += 0.1;
                }
            }

            //if b is more or equals than 7 do the following loop
            else
            {
                //run 7 times of the loop
                for (int i = 0; i < 7; i++)
                {
                    //update fine by 0.1
                    fine += 0.1;
                }
                //run b - 7 times of the loop
                for (int i = 0;i < b - 7; i++)
                {
                    //update fine by 0.1
                    fine += 0.2;
                }
            }

            // Multiply the fine by the number of books
            fine *= a;

            return fine;
        }
    }
}
