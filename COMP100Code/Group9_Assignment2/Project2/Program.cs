namespace Project2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Colling DisplayHorizontalStars 3 times");
            DisplayHorizontalStars(0);
            Console.WriteLine();
            DisplayHorizontalStars(5);
            Console.WriteLine();
            DisplayHorizontalStars(10);
            Console.WriteLine();

            Console.WriteLine("Colling DisplayVerticalStars 3 times");
            DisplayVerticalStars(0);
            Console.WriteLine();
            DisplayVerticalStars(5);
            Console.WriteLine();
            DisplayVerticalStars(10);
            Console.WriteLine();

            Console.WriteLine("Colling CalculateAndDisplayVolume 3 times");
            CalculateAndDisplayVolume(1);
            CalculateAndDisplayVolume(2);
            CalculateAndDisplayVolume(10);
            Console.WriteLine();

            Console.WriteLine("Colling CalculateAndDisplayTax 5 times");
            CalculateAndDisplayTax(10, "on");
            CalculateAndDisplayTax(1, "On");
            CalculateAndDisplayTax(20, "QC");
            CalculateAndDisplayTax(100, "qC");
            CalculateAndDisplayTax(25, "BC");
            Console.WriteLine();

            Console.WriteLine("Colling DisplaySineTable 3 times");
            DisplaySineTable(startAngle: 0, increment: 0.1, numberOfRows: 5);
            Console.WriteLine();
            DisplaySineTable(startAngle: 0.5, increment: 0.05, numberOfRows: 5);
            Console.WriteLine();
            DisplaySineTable(startAngle: 1, increment: 0.10, numberOfRows: 5);
            Console.WriteLine();

            Console.WriteLine("Colling HeightConversion 3 times");
            HeightConversion(90);
            HeightConversion(120);
            HeightConversion(275);
        }

        //Dingpei Chen 301450285
        //1.Write a method called DisplayHorizontalStars(int numberOfStars).
        //This method will output the number of stars horizontally specified by its argument. 
        public static void DisplayHorizontalStars(int numberOfStars)
        {
            //print * by the number assigned by user 
            for (int i = 0; i < numberOfStars; i++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }

        //Dingpei Chen 301450285
        //2.Write a method similar to the one above that displays a vertical line of stars. 
        public static void DisplayVerticalStars(int numberOfStars)
        {
            //print * by the number assigned by user 
            for (int i = 0; i < numberOfStars; i++)
            {
                Console.WriteLine("*");
            }
        }

        // Mohamed Abdulkadir 301469737

        /*3.Write a method that accepts an argument of type double.
        * The method will calculate and display the volume of a sphere with radius specified by its argument.
        * [V = 4/3 πr^3]. Use Math.PI for the value of 𝝅.
        */
        public static void CalculateAndDisplayVolume(double radius)
        {
            // Declare a variable to store the volume
            double volume;

            // Calculate the volume using the formula V = 4/3 * π * r^3
            volume = (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);

            // Display the volume result
            Console.WriteLine($"The volume of the sphere with radius {radius} is {volume:f2}");
        }

        //Dingpei Chen 301450285
        //4.Write a method that takes two arguments: a cost price and a two-letter province code.
        //It will calculate and display the selling price.
        //(If province is Ontario a tax of 13% is added to the price,
        //if the province is Quebec a tax of 17% is added to the cost price.
        //There is no tax for the rest of the provinces and territories). 
        public static void CalculateAndDisplayTax(double cost, string province)
        {
            //transform the province string to lowercase
            province = province.ToLower();

            //if the province is on
            if (province == "on")
            {
                //apply ontario tax rate
                cost *= 1.13;
            }

            //if the province is qc
            else if (province == "qc")
            {
                //apply quebec tax rate
                cost *= 1.17;
            }

            //output the cost
            Console.WriteLine($"The selling price is {cost:c}");
        }

// Mohamed Abdulkadir 301469737

/*5.Modify the DisplaySineTable() method in the previous section to accept the start value,
* the step size and number of rows as argument to the method.
*/
public static void DisplaySineTable(double startAngle, double increment, int numberOfRows)
{
    // Declare the sineValue variable
    double sineValue;

    // Loop through the number of rows
    for (int i = 0; i < numberOfRows; i++)
    {
        // Calculate the sine value for the current angle
        sineValue = Math.Sin(startAngle);

        // Display the current angle and its sine value
        Console.WriteLine($"Angle: {startAngle:f2} | Sine: {sineValue:f4}");

        // Increase the angle by the increment for the next row
        startAngle += increment;
    }
}


        // Mohamed Abdulkadir 301469737

        /*6.Write a method that converts a person’s height from centimeter to meters and centimeters and display the result on the console.
        * In your main method, you should call this method three times with argument 90, 120 and 275.
        */
        public static void HeightConversion(int height)
        {
            // Convert the height to meters
            int meters = height / 100;

            // Get the remaining centimeters
            int centimeters = height % 100;

            // Display the height in meters and centimeters
            Console.WriteLine($"{height} cm is {meters} meters and {centimeters} centimeters.");
        }
    }
}
