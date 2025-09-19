/* Write a C program that continuously requests a grade.
If the grade is less than 0 or greater than 100, your program should
print an appropriate message informing the user that an invalid
grade has been entered,
else the grade should be added to a total.
If the grade is 999, the program should exit the loop and display the sum, number of valid grades
and the average of the valid grades entered. (You must NOT display an invalid message)
P.S. The value 999 is use to terminate the cycle and should not be used in any of the calculation.
You must not display an “Invalid grade”
*/

//input
int grade;

//output
int total = 0;
double averageGrade;
int invalidGrades = 0;
int validGrades = 0;

//while the sum of all valid grade is less or equal than 999, run the loop
while (total <= 999)
{
    //prompt and get the grade
    Console.WriteLine("Please enter the grade");
    grade = Convert.ToInt32(Console.ReadLine());
    //if the grade is less than 0 or greater than 100 such grade is invalidand should continue the programme
    if (grade < 0 || grade > 100)
    {
        //print invalid message
        Console.WriteLine("An invalid grade has been entered");
        //invalid counter + 1
        invalidGrades++;
    }
    //otherwise if the number is within 0 - 100
    else
    {
        //add such grade to the total sum counter
        total = total + grade;
        //valid grade counter + 1
        validGrades++;
    }
}

//output
averageGrade = total / validGrades;
Console.WriteLine($"{"sum is:"}                   {total}");
Console.WriteLine($"{"number of valid grade is:"} {validGrades}");
Console.WriteLine($"{"number of valid grade is:"} {invalidGrades}");
Console.WriteLine($"{"average valid grades:"}     {averageGrade}");