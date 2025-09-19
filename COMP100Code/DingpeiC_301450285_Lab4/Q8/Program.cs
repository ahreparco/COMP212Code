//output
int sum = 0;
int counter = 0;
double average = 0;

//a: a loop to print numbers
do
{
    //prompt and get user number input
    Console.WriteLine("enter a number");
    //sum equals to user's input + its original value
    sum = sum + Convert.ToInt32(Console.ReadLine());
    //counter + 41
    counter++;

} //break the loop when sum exceed 100
while (sum <= 100);

//display
//average is equals to sum / counter
average = sum / counter;
Console.WriteLine($"{"The sum is"}     {sum}");
Console.WriteLine($"{"The average is"} {average}");