/*The customer hands you a bill (let’s call it the customer payment).
You need a program to calculate the change to give back.
Your goal is to minimize the number of bills you hand out.
*/

//input
double purchaseAmount;
double customerPayment;
double changeNeeded;

//output
int twenty;
int ten;
int five;
int one;

//process
//prompt and ask for purchase amount
Console.WriteLine("Please input the purchase amount");
purchaseAmount = Convert.ToDouble(Console.ReadLine());
//prompt and ask for customer payment
Console.WriteLine("Please input the customer payment");
customerPayment = Convert.ToDouble(Console.ReadLine());
//calculate change needed
changeNeeded = customerPayment - purchaseAmount;
//store the total change needed
double TOTALCHANGENEEDED = changeNeeded;

//getting the twenty dollars bill needed
twenty = (int)(changeNeeded / 20);
changeNeeded = changeNeeded % 20;
//getting the ten dollars bill needed
ten = (int)(changeNeeded / 10);
changeNeeded = changeNeeded % 10;
//getting the five dollars bill needed
five = (int)(changeNeeded / 5);
changeNeeded = changeNeeded % 5;
//getting the one dollar bill needed
one = (int)(changeNeeded / 1);
changeNeeded = changeNeeded % 1;

//display different denominations of bills needed, total change needed and the reminder
Console.WriteLine("number of $20 bills: " + twenty + "\r\nnumber of $10 bills: " + ten +
    "\r\nnumber of $5 bills: " + five + "\r\nnumber of $1 bills: " + one +
    "\r\nrest: " + changeNeeded + "\r\nchange: " + TOTALCHANGENEEDED);