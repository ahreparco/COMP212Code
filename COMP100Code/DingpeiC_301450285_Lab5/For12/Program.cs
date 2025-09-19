//process
//print the table required
Console.WriteLine("x     2x²   - x    - 6   y");

//print the variables 
for (double i = 1; i <= 5; i+= 0.5)
{
    double y = 2 * i * i - i - 6;
    Console.WriteLine(String.Format("{0,-5} {1,-5} {2,-5} {3,-5} {4,-5}", i, 2 * i * i, -i, -6, y));
}
