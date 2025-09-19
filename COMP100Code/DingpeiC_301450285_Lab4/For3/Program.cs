//do-while loop
int counter = 1, stop = 10, sum = 0; //initializer
//output
double average;
do
{
    //prompt and get number
    Console.WriteLine($"{"Please enter value #"} {counter}{":"}");
    //sum = sum + user input
    sum += Convert.ToInt32(Console.ReadLine());
    //update counter by 1
    counter++;
} while (counter <= stop); //checker
//average = sum / stop
average = sum / stop;

//display average
Console.WriteLine(average);
Console.WriteLine("--------------------------");

//while loop
int counter1 = 1, stop1 = 10, sum1 = 0; //initializer
//output
double average1 = 0;
while (counter1 <= stop1) //checker
{
    //prompt and get number
    Console.WriteLine($"{"Please enter value #"} {counter1}{":"}");
    //sum = sum + user input
    sum1 += Convert.ToInt32(Console.ReadLine());
    //update counter1 by 1
    counter1++;
}
//average1 = sum1 / stop1
average1 = sum1 / stop1;
//display average
Console.WriteLine(average1);
Console.WriteLine("--------------------------");

//for loop
//processing items
int sum2 = 0;
//output
double average2 = 0;
// initializer checker updater
for (int counter2 = 1, stop2 = 10; counter2 <= stop2; counter2++)
{
    //prompt and get number
    Console.WriteLine($"{"Please enter value #"} {counter2}{":"}");
    //sum = sum + user input
    sum2 += Convert.ToInt32(Console.ReadLine());
}
//display average
Console.WriteLine(average2);