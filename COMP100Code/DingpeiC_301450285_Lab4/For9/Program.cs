//output
double principal = 1000;

//processing items
int counter = 1;
double interest = 1.08;

//print the required table title and line
Console.WriteLine("Year   Balance");

//a: a loop to print variables
do
{
    //principal = principal*interest
    principal *= interest;
    //print both principal and principal+interest value on the same line
    Console.WriteLine(String.Format("{0,-6} {1,-6}", counter, principal.ToString("F2")));
    //update counter by 1
    counter++;
}//if the counter reached 10, break the loop
while (counter <= 10);
