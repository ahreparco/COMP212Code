//input
long sum = 0;
int counter = 1000000;

//a: a loop to print numbers
do
{
    //determine wether the counter is a multiple of 3
    if (counter % 3 == 0)
    {
        //sum is equal to sum + counter
        sum = sum + counter;
    }
    //counter + 1
    counter++;
}//if the counter is equal to 61, break the loop
while (counter < 2000001);

//diaplay
Console.WriteLine($"{"the sum is "} {sum:n}");
