//processing item
int counter = 10;

//a: a loop to print numbers
do
{
    //print counter
    Console.WriteLine(counter);
    //counter + 1
    counter++;
    //determine wether the counter is a multiple of 7
    if (counter % 7 == 0)
    {
        //print * before the number if true
        Console.Write("*");
    }
}//if the counter is equal to 41, break the loop
while (counter < 41);