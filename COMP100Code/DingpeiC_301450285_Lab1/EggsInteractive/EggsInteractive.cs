/*2.Modify the Eggs program to create a new one named EggsInteractive that prompts
 the user for and accepts a number of eggs for each chicken.
*/

//input
int chicken1;
int chicken2;
int chicken3;
int chicken4;

//output
int dozens;
int totalEggs;
int remaindingEggs;

//process
//prompt and ask for the eggs laid by chicken1
Console.WriteLine("Please input the eggs laid by chicken1");
chicken1 = Convert.ToInt32(Console.ReadLine());
//prompt and ask for the eggs laid by chicken2
Console.WriteLine("Please input the eggs laid by chicken2");
chicken2 = Convert.ToInt32(Console.ReadLine());
//prompt and ask for the eggs laid by chicken3
Console.WriteLine("Please input the eggs laid by chicken3");
chicken3 = Convert.ToInt32(Console.ReadLine());
//prompt and ask for the eggs laid by chicken4
Console.WriteLine("Please input the eggs laid by chicken4");
chicken4 = Convert.ToInt32(Console.ReadLine());
//accepting the total number of eggs received from the user
totalEggs = chicken1 + chicken2 + chicken3 + chicken4;
//dozens equals to the eggs laid by all four chickens over 12
dozens = (chicken1 + chicken2 + chicken3 + chicken4) / 12;
//remainding eggs equals to the ramainding eggs laid by all four chickens over 12
remaindingEggs = (chicken1 + chicken2 + chicken3 + chicken4) % 12;

//display dozens and remainding eggs
Console.WriteLine($"{"A total of"} {totalEggs} {"eggs is"} {dozens} {"dozens and"} {remaindingEggs} {"eggs."}");

