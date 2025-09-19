//output
int celsius = 100;
double fahrenheit = 0;

//print the required table title and line
Console.WriteLine("Celsius     Fahrenheit");
Console.WriteLine("----------------------");

//a: a loop to print degrees
do
{
    //fahrenheit = 9 / 5.0 * celsius + 32;
    fahrenheit = 9 / 5.0 * celsius + 32;
    //print both celsius and fahrenheit value on the same line
    Console.WriteLine(String.Format("{0,-11} {1,-11}", celsius, fahrenheit));
    //celsius = celsius - 10
    celsius -= 10;
}//if the counter reached 0, break the loop
while (celsius >= 0);