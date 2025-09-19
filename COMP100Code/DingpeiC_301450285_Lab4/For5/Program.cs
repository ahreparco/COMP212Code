//do-while loop
int counter = 3, stop = 30; //initializer
//output
double meters = 0;
//table title
Console.WriteLine("Feet     Meters");
Console.WriteLine("----------------");
do
{
    //meters = counter * 3.28
    meters = counter * 3.28;
    //print feet and equivalent meters
    Console.WriteLine(String.Format("{0,-8} {1, -8}", counter, meters.ToString("F2")));
    //update counter by 3
    counter+=3;
} while (counter <= stop); //checker

Console.WriteLine("**************************");

//while loop
int counter1 = 3, stop1 = 30; //initializer
//output
double meters1 = 0;
//table title
Console.WriteLine("Feet     Meters");
Console.WriteLine("----------------");

while (counter1 <= stop1) //checker
{
    //meters1 = counter1 * 3.28
    meters1 = counter1 * 3.28;
    //print feet and equivalent meters
    Console.WriteLine(String.Format("{0,-8} {1, -8}", counter1, meters1.ToString("F2")));
    //update counter by 3
    counter1 += 3;
}
Console.WriteLine("**************************");

//for loop
//output
double meters2 = 0;
//table title
Console.WriteLine("Feet     Meters");
Console.WriteLine("----------------");
// initializer checker updater
for (int counter2 = 3, stop2 = 30; counter2 <= stop2; counter2+=3)
{
    //meters2 = counter2 * 3.28
    meters2 = counter2 * 3.28;
    //print feet and equivalent meters
    Console.WriteLine(String.Format("{0,-8} {1, -8}", counter2, meters2.ToString("F2")));
}

