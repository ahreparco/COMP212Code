//do-while loop
int counter = 10, stop = 20; //initializer
//output
double litres = 0;
//table title
Console.WriteLine("Gallons     Litres");
Console.WriteLine("--------------------------");
do
{
    //litres = counter * 3.785
    litres = counter * 3.785;
    //print gallons and equivalent litres
    Console.WriteLine(String.Format("{0,-10} {1, -10}", counter, litres.ToString("F2")));
    //update counter by 1
    counter++;
} while (counter <= stop); //checker

Console.WriteLine("**************************");

//while loop
int counter1 = 10, stop1 = 20; //initializer
//output
double litres1 = 0;
//table title
Console.WriteLine("Gallons     Litres");
Console.WriteLine("--------------------------");

while (counter1 <= stop1) //checker
{
    //litres = counter * 3.785
    litres1 = counter1 * 3.785;
    //print gallons and equivalent litres
    Console.WriteLine(String.Format("{0,-10} {1, -10}", counter1, litres1.ToString("F2")));
    //update counter1 by 1
    counter1++;
}
Console.WriteLine("**************************");

//for loop
//output
double litres2 = 0;
//table title
Console.WriteLine("Gallons     Litres");
Console.WriteLine("--------------------------");
// initializer checker updater
for (int counter2 = 10, stop2 = 20; counter2 <= stop2; counter2++)
{
    //litres = counter * 3.785
    litres2 = counter2 * 3.785;
    //print gallons and equivalent litres
    Console.WriteLine(String.Format("{0,-10} {1, -10}", counter2, litres2.ToString("F2")));
}
