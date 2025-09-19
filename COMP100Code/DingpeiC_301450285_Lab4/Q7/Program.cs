//processing item
int sum = 0;

//a: a loop to print numbers
do
{
    //prompt and get user number input
    Console.WriteLine("enter a number");
    //sum equals to user's input + its original value
    sum = sum + Convert.ToInt32(Console.ReadLine());

} //break the loop when sum exceed 100
while (sum <= 100);

//display
Console.WriteLine($"{"The sum is"} {sum}");