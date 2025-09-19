//input
double principal = 1000;
double interest = 1.06;

//process
//print the required table
Console.WriteLine(" year1     year2     year3     year4     year5     year6     year7     year8     year9     year10");
//do the following statement 7 times
for (int i = 1; i <= 7; i++) 
{
    //do the following statement 7 times
    for (int j = 1; j <= 10; j++)
    {
        //print the principal + interest for each year in 10 years
        Console.Write($"{principal * interest:f2}   ");
        //update principal *= interest
        principal *= interest;
    }
    //interest + 1% for the next row
    interest += 0.01;
    //reset principal
    principal = 1000;
    //write in new line
    Console.WriteLine();
}
