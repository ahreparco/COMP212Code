//do-while loop
int counter = 1, stop = 5; //initializer
//output
int sum = 0; 
do
{
    //prompt and get number
    Console.WriteLine($"{"Please enter value #"} {counter}{":"}");
    //sum = sum + user input
    sum += Convert.ToInt32( Console.ReadLine() );
    counter++; //update counter by 1
} while (counter <= stop); //checker
//display sum
Console.WriteLine(sum);
Console.WriteLine("--------------------------");

//while loop
int counter1 = 1, stop1 = 5; //initializer
//output
int sum1 = 0;
while (counter1 <= stop1) //checker
{
    //prompt and get number
    Console.WriteLine($"{"Please enter value #"} {counter1}{":"}");
    //sum = sum + user input
    sum1 += Convert.ToInt32(Console.ReadLine());
    //update counter1 by 1
    counter1++;
}
//display sum
Console.WriteLine(sum1);
Console.WriteLine("--------------------------");

//for loop
//output
int sum2 = 0;
// initializer checker updater
for (int counter2 = 1, stop2 = 5; counter2 <= stop2; counter2++)
{
    //prompt and get number
    Console.WriteLine($"{"Please enter value #"} {counter2}{":"}");
    //sum = sum + user input
    sum2 += Convert.ToInt32(Console.ReadLine());
}
//display sum
Console.WriteLine(sum2);