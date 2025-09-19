/*Write a console-based program that prompts the user for an hourly pay rate and hours worked. 
  Compute gross pay (hours times pay rate), withholding tax, and net pay (gross pay minus withholding tax). 
  Withholding tax is computed as a percentage of gross pay based on the following:
    Gross Pay                   	Withholding Percentage
    Up to and including 400.00	              12%
    More than 400.00	                      15%
*/

//input
double hourlyWage;
int workHour;

//output
double grossPay;
double withholdingTax;
double netPay;

//processing 
//prompts and get the user for an hourly pay rate .
Console.WriteLine("Please input the hourly pay rate.");
hourlyWage = Convert.ToDouble(Console.ReadLine());
//prompts and get the user for the hours worked.
Console.WriteLine("Please input the hours worked");
workHour = Convert.ToInt32(Console.ReadLine());
//calculating gross pay
grossPay = hourlyWage * workHour;
//determine the the user's withholding percentage
if(grossPay > 400)
{
    //if the gross pay is larger than $400
    withholdingTax = grossPay * 0.15;
}
else
{
    //if the gross pay is smaller than $400
    withholdingTax = grossPay * 0.12;
}
//calculate net pay
netPay = grossPay - withholdingTax;
//display gross pay, withholding tax, net pay
Console.WriteLine($"{"Gross pay:"} {grossPay:c} \n{"Withholding tax:"} {withholdingTax:c} \n{"Net pay:"} {netPay:c}");