//for loop
//table title
Console.WriteLine("number    square    cube");
Console.WriteLine("--------------------------");
// initializer checker updater
for (int counter2 = 10, stop2 = 0; counter2 >= stop2; counter2 -=1)
{
    //output
    int counterSquare2 = counter2 * counter2;
    int counterCube2 = counterSquare2 * counter2;
    //print counter and its aquare and cube
    Console.WriteLine(String.Format("{0,-9} {1, -9} {2, -9}", counter2, counterSquare2, counterCube2));
}