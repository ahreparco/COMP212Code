//output
const int DEPRECIATION = 4000;
int year = 1;
int endOfYearValue = 24000;
int accumulatedDepreciation = 4000;

//print the required table title and line
Console.WriteLine("                          End-Of-Year      Accumulated");
Console.WriteLine("Year     DEPRECIATION        Value        Depreciation");
Console.WriteLine("-----   --------------    ------------    -------------");

//a: a loop to print degrees
do
{
    Console.WriteLine(String.Format("{0,-13}{1,-16}{2,-16}{3,-11}", year, DEPRECIATION, endOfYearValue, accumulatedDepreciation));
    year++;
    endOfYearValue -= 4000;
    accumulatedDepreciation += 4000;
}//if the End-Of-Year value reached 0, break the loop
while (endOfYearValue >= 0);