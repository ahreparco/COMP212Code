//input
double principal = 0;
double interest = 0;
int years = 0;

//process
//prompt and get principal
Console.WriteLine("Enter the principal in bank");
principal = Convert.ToDouble(Console.ReadLine());
//storing the initial value
double principal1 = principal;
//prompt and get years
Console.WriteLine("Enter the years you intented to put in bank");
years = Convert.ToInt32(Console.ReadLine());
//prompt and get interest
Console.WriteLine("Enter the interest in decimal");
interest = Convert.ToDouble(Console.ReadLine());
//print the required table
for (int i = 1; i < years; i++)
{
    Console.Write($"{" year      "}{i}");
}
Console.WriteLine();

//do the following statement n times inputed by the user
for (int i = 1; i <= 7; i++)
{
    //do the following statement n times inputed by the user
    for (int j = 1; j <= years; j++)
    {
        //print the principal + interest for each year in 10 years
        Console.Write($"{principal + principal * interest:c}   ");
        //update principal *= interest
        principal = principal + principal * interest;
    }
    //interest + 1% for the next row
    interest += 0.01;
    //reset principal
    principal = principal1;
    //write in new line
    Console.WriteLine();
}