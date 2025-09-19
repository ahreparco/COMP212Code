//do-while loop
//processing items
int counter = 0, stop = 20; //initializer
//table title
Console.WriteLine("number    square    cube");
Console.WriteLine("--------------------------");
do
{
    //output
    int counterSquare = counter * counter;
    int counterCube = counterSquare * counter;
    //print counter and its aquare and cube
    Console.WriteLine(String.Format("{0,-9} {1, -9} {2, -9}", counter, counterSquare, counterCube)); 
    counter += 2; //update counter by 2

} while (counter <= stop); //checker
Console.WriteLine("--------------------------");

//while loop
//processing items
int counter1 = 0, stop1 = 20; //initializer
//table title
Console.WriteLine("number    square    cube");
Console.WriteLine("--------------------------");
while (counter1 <= stop1) //checker
{
    int counterSquare1 = counter1 * counter1;
    int counterCube1 = counterSquare1 * counter1;
    //print counter and its aquare and cube
    Console.WriteLine(String.Format("{0,-9} {1, -9} {2, -9}", counter1, counterSquare1, counterCube1));
    counter1 += 2; //update counter by 2
}
Console.WriteLine("--------------------------");

//for loop
//table title
Console.WriteLine("number    square    cube");
Console.WriteLine("--------------------------");
// initializer checker updater
for (int counter2 = 0, stop2 = 20; counter2 <= stop2; counter2 += 2)
{
    int counterSquare2 = counter2 * counter2;
    int counterCube2 = counterSquare2 * counter2;
    //print counter and its aquare and cube
    Console.WriteLine(String.Format("{0,-9} {1, -9} {2, -9}", counter2, counterSquare2, counterCube2));
}


