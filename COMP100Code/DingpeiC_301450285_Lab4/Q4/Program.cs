//processing item
int counter = 1;

//a: a loop to print numbers
do
{
    //determine wether the counter is a multiple of 5
    if (counter % 5 == 0)
    {
        //print * after the number if true
        Console.WriteLine($"{counter}{"*"}");
    }
    //print counter only otherwise
    else
    {
        Console.WriteLine(counter);
    }
    //counter + 1
    counter++;
}//if the counter is equal to 21, break the loop
while (counter < 21);