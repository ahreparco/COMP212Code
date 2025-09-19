/*1.Write a program named Eggs that declares four variables to hold the number of eggs produced in a month by each of four chickens and assign a value to each variable.
  Sum the eggs, then display the total in dozens and eggs. For example, a total of 127 eggs is 10 dozen and 7 eggs.
*/

//input
int chicken1 = 133;
int chicken2 = 543;
int chicken3 = 323;
int chicken4 = 86;

//output
int dozens;
int totalEggs;
int remaindingEggs;

//process
//calculating the total eggs laid by 4 chickens
totalEggs = chicken1 + chicken2 + chicken3 + chicken4;
//dozens equals to the eggs laid by all four chickens over 12
dozens = (chicken1 + chicken2 + chicken3 + chicken4) / 12;
//remainding eggs equals to the ramainding eggs laid by all four chickens over 12
remaindingEggs = (chicken1 + chicken2 + chicken3 + chicken4) % 12;

//display dozens and remainding eggs
Console.WriteLine($"{"A total of"} {totalEggs} {"eggs is"} {dozens} {"dozens and"} {remaindingEggs} {"eggs."}");

