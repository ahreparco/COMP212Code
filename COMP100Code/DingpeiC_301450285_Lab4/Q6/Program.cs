//processing item
int counter = 20;

//a: a loop to print numbers
do
{
    //determine wether the counter is a multiple of 3
    if (counter % 3 == 0)
    {
        //print a blankline if true
        Console.WriteLine();
    }
    //print counter otherwise
    else
    {
        Console.WriteLine(counter);
    }
    //counter + 1
    counter++;
}//if the counter is equal to 61, break the loop
while (counter < 61);