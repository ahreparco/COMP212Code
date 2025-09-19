//input
char start;
char end;

//process
int startint;
int endint;
do
{
    //prompt and get the start alphabet
    Console.WriteLine("enter start value");
    start = Console.ReadKey().KeyChar;
    Console.WriteLine();
    //prompt and get the end alphabet
    Console.WriteLine("enter end value");
    end = Console.ReadKey().KeyChar;
    Console.WriteLine();
} while ((int) end < (int) start);

//cast char variables into int
startint = (int) start;
endint = (int) end;

//printing the required table
Console.WriteLine("Letter Decimal Octal  Hex");

for (int i = startint; i <= endint; i++)
{
    Console.WriteLine(String.Format("{0,-7} {1,-7} {2,-5} {3,-6}", Convert.ToChar(i), i, Convert.ToString(i, 8), Convert.ToString(i, 16)));
}


