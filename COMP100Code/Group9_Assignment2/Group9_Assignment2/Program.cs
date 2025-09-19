using System.Runtime.Intrinsics.X86;

namespace Project1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Calculate Tuition");
            CalculateTuition();
            Console.WriteLine("\nCalculate Area Of Circle");
            CalculateAreaOfCircle();
            Console.WriteLine("\nCalculate Sale Commission");
            CalculateSaleCommission();
            Console.WriteLine("\nDisplay Sine Table");
            DisplaySineTable();
        }

        //Dingpei Chen 301450285
        //1.Write a method called CalculateTuition().
        //This method will prompt the user for the number of courses that
        //she is currently taking and then calculate and display the tuition cost.
        //(cost = number of course * 569.99). 
        public static void CalculateTuition()
        {
            //input
            int numberOfCourse;
            //outpput
            double cost;

            //prompt and get the number of courses 
            Console.WriteLine("Input the number of courses");
            numberOfCourse = Convert.ToInt32(Console.ReadLine());

            //cost = number of course * 569.99
            cost = numberOfCourse * 569.99;

            //output the cost
            Console.WriteLine($"The tuition cost is {cost:c}");
        }

        // Mohamed Abdulkadir 301469737

        /*2.Write a method call CalculateAreaOfCircle().
        * This method will prompt the user for the radius of a circle and then calculate and display the area.
        * [A = πr²]. Use Math.Pi for the value of π.
        */
        public static void CalculateAreaOfCircle()
        {
            // Declare the variables for radius and area
            double radius;
            double area;

            // Prompt the user to enter the radius of the circle
            Console.WriteLine("Enter the radius of the circle:");

            // Get the input from the user and convert it to a double
            radius = Convert.ToDouble(Console.ReadLine());

            // Calculate the area using the formula A = π * r^2
            area = Math.PI * Math.Pow(radius, 2);

            // Display the calculated area to the user
            Console.WriteLine($"The area of the circle is {area:f2} square units.");
        }

        //Dingpei Chen 301450285
        //3.Write a method call CalculateSaleCommission(), that prompts the user for his sales figure,
        //and then calculate and display his commission. (commission = 25% of sales in excess of 1000.
        //If sales are equal to or below $1000.00 there is no commission) 
        public static void CalculateSaleCommission()
        {
            //output
            double commission;
            //prompt and get the sales figure
            Console.WriteLine("Enter your sales figure");
            commission = Convert.ToDouble(Console.ReadLine());

            //if the sales figure is larger than 1000
            if (commission > 1000)
            {
                commission /= 4;
            }
            //if the sales figure is less than 1000
            else if (commission <= 1000)
            {
                commission = 0;
            }

            //output commission
            Console.WriteLine($"Your commission is {commission:c}");
        }

        // Mohamed Abdulkadir 301469737

        // 4. Write a method called DisplaySineTable(), that prompts the user for a starting value and a step size.
        // The method will calculate and display a table (10 rows) of sine values based on the user input.
        // Use the built-in method Math.Sin() to obtain the sine of an angle.
        // e.g., if the starting value is 0.5 and the step size is 0.03, the method will display the following table:

        public static void DisplaySineTable()
        {
            // Declare variables 
            double startValue;
            double stepSize;
            double angle;
            double sineValue;
            double radians;

            // Prompt the user for the starting value
            Console.WriteLine("Enter the starting value:");

            // Get the starting value from the user and convert it to a double
            startValue = Convert.ToDouble(Console.ReadLine());

            // Prompt the user for the step size
            Console.WriteLine("Enter the step size:");

            // Get the step size from the user and convert it to a double
            stepSize = Convert.ToDouble(Console.ReadLine());

            // Display a table header for the user to understand the output
            Console.WriteLine("Angle\tSine Value");

            // Loop 10 times to calculate and display the sine of the angle
            for (int i = 0; i < 10; i++)
            {
                // Calculate the angle for this row
                angle = startValue + (i * stepSize);

                // Convert angle from degrees to radians
                radians = angle * (Math.PI / 180.0);
 
                // Calculate the sine of the angle using Math.Sin()
                sineValue = Math.Sin(radians);

                // Display the angle and the sine value, formatted to 2 decimal places
                Console.WriteLine($"{angle:f2}\t{sineValue:f4}");
            }
        }
    }
}
