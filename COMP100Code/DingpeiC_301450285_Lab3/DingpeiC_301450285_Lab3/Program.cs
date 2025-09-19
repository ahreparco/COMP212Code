/* 1.Write a console-based program named MarshallsRevenue that prompts the user for the number of interior and exterior murals 
     scheduled to be painted during the next month by Marshall’s Murals.
     It also prompts the user for a numeric value for the month being scheduled.
     The programs compute the expected revenue for each type of mural. 
     The application also displays the total expected revenue and a statement that indicates
     whether more interior murals are scheduled than exterior ones.
     Based on the month the pricing and number of scheduled murals is as follows:
•	Because of uncertain weather conditions, exterior murals cannot be painted in December through February,
    so change the number of exterior murals to 0 for those months.
•	Marshall prefers to paint exterior murals in May, September, and October.
    To encourage business, he charges only $699 for an exterior mural during those months. Exterior murals in other months cost $750.
•	Marshall prefers to paint interior murals in July and August, so he charges only $450 for an interior mural during those months.
    Interior murals in other months cost $500.
*/

//input
int interior;
int exterior;
int month;

//output
int interiorAvenue;
int exteriorAvenue;
int total;

//processing items
int interiorFee = 500;
int exteriorFee = 750;

//process
//prompt and get the interior murals scheduled
Console.WriteLine("please input the interior murals scheduled");
interior = Convert.ToInt32(Console.ReadLine());
//prompt and get the exterior murals scheduled
Console.WriteLine("please input the exterior murals scheduled");
exterior = Convert.ToInt32(Console.ReadLine());
//prompt and get the month
Console.WriteLine("please input the month");
month = Convert.ToInt32(Console.ReadLine());

//determine the discount and date for the murals scheduled
switch (month)
{
    //in december, january, febuary no exterior work should be done
    case 1:
    case 2:
    case 12:
        exterior = 0;
        break;
    
    //in may, september, october exterior fee is discounted to $699
    case 5:
    case 9:
    case 10:
        exteriorFee = 699;
        break;

    //in july, august interior fee is discounted to $450
    case 7:
    case 8:
        interiorFee = 450;
        break;

    default:
        break;
}

//calculate interiorAvenue = interior * interiorFee
interiorAvenue = interior * interiorFee;
//calculate exteriorAvenue = exterior * exteriorFee;
exteriorAvenue = exterior * exteriorFee;
//calculate total = interiorAvenue + exteriorAvenue;
total = interiorAvenue + exteriorAvenue;

//determine whether interior or exterior has more work orders
//output more interior murals are scheduled than exterior ones if there's more interior work
if (interior > exterior)
{
    Console.WriteLine("more interior murals are scheduled than exterior ones");
}
//output more interior murals are scheduled than exterior ones if there's more interior work
else if (exterior > interior)
{
    Console.WriteLine("more exterior murals are scheduled than interior ones");
}
//output there are same exterior and interior murals scheduled if both of them have the same work order
else
{
    Console.WriteLine("there are same exterior and interior murals scheduled");
}

//display avenue
Console.WriteLine($"{"the interior mural avenue is"} {interiorAvenue}");
Console.WriteLine($"{"the exterior mural avenue is"} {exteriorAvenue}");
Console.WriteLine($"{"the total expected revenue is"} {total}");