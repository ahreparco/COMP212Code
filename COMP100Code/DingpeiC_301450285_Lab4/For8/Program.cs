//output
double celsius;
int startFahrenheit;
int endFahrenheit;
int increment;

//prompt and get the starting value in fahrenheit
Console.WriteLine("enter the starting value in fahrenheit");
startFahrenheit = Convert.ToInt32(Console.ReadLine());
//prompt and get the ending value in fahrenheit
Console.WriteLine("enter the ending value in fahrenheit");
endFahrenheit = Convert.ToInt32(Console.ReadLine());
//prompt and get the increment in fahrenheit
Console.WriteLine("enter the increment in fahrenheit");
increment = Convert.ToInt32(Console.ReadLine());

//print the required table title and line
Console.WriteLine("Fahrenheit   Celsius");
Console.WriteLine("----------------------");

//a: a loop to print degrees
do
{
    //celsius = (startFahrenheit - 32) / 9 * 5
    celsius = (startFahrenheit - 32) / 9 * 5;
    //print both celsius and fahrenheit value on the same line
    Console.WriteLine(String.Format("{0,-12} {1,-11}", startFahrenheit, celsius));
    //update starting fahrenheit by + increment
    startFahrenheit += increment;
}//if the counter reached the ending value, break the loop
while (startFahrenheit <= endFahrenheit);