//input
int number;

//process
int reverseDigit;
//prompt and get number
Console.WriteLine("Please enter the number");
number = Convert.ToInt32(Console.ReadLine());

//do following statments
do
{
    //reverseDigit = number % 10;
    reverseDigit = number % 10;
    //number /= 10;
    number /= 10;
    //print reverse Digit
    Console.Write(reverseDigit);
    //break when the number reach 0
} while (number > 0);