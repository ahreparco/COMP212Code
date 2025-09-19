namespace Project3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double arg1;
            double arg2;
            double arg3;
            Console.WriteLine($"The force the moon and the earth attract each other is {CalculateGravitationalForce(5.972e24, 7.348e22, 3.844e8):e}N");
            Console.WriteLine();

            arg1 = 5.83;
            arg2 = 4.24;
            arg3 = 8.0;
            Console.WriteLine($"a:{arg1:f} b:{arg2:f} c:{arg3:f} area:{HeronFormula(arg1, arg2, arg3):f}");
            Console.WriteLine();

            arg1 = 0;
            Console.WriteLine($"F:{arg1:f} C:{ConvertFahrenheitToCelsius(arg1):f}");
            arg1 = 32;
            Console.WriteLine($"F:{arg1:f} C:{ConvertFahrenheitToCelsius(arg1):f}");
            arg1 = 212;
            Console.WriteLine($"F:{arg1:f} C:{ConvertFahrenheitToCelsius(arg1):f}");
            Console.WriteLine();

            arg1 = -196;
            Console.WriteLine($"C:{arg1:f} K:{ConvertCelsiusToKelvin(arg1):f}");
            arg1 = 0;
            Console.WriteLine($"C:{arg1:f} K:{ConvertCelsiusToKelvin(arg1):f}");
            arg1 = 100;
            Console.WriteLine($"C:{arg1:f} K:{ConvertCelsiusToKelvin(arg1):f}");
            Console.WriteLine();

            arg1 = -196;
            Console.WriteLine($"F:{arg1:f} K:{ConvertFahrenheitToKelvin(arg1):f}");
            arg1 = 0;
            Console.WriteLine($"F:{arg1:f} K:{ConvertFahrenheitToKelvin(arg1):f}");
            arg1 = 100;
            Console.WriteLine($"F:{arg1:f} K:{ConvertFahrenheitToKelvin(arg1):f}");
        }

        //Dingpei Chen 301450285
        //1.“Newton's law of universal gravitation states that every point mass in the universe attracts
        //every other point mass with a force that is directly proportional to the product of their masses
        //and inversely proportional to the square of the distance between them.”
        //Write a method called CalculateGravitationalAttraction() that takes three double arguments
        //(masses of the two bodies and the distance between them).
        //The method will calculate and return the force of attraction between them. 
        //[F = Gm1m2/d2, where G = 6.673*10^-11].
        public static double CalculateGravitationalForce(double m1, double m2, double d2)
        {
            //declare G = 6.673*10^-11
            double G = 6.673 * Math.Pow(10, -11);
            //declare f = Gm1m2/d2
            double F = G * m1 * m2 / d2;
            return F;
        }

        //Dingpei Chen 301450285
        //2.Heron’s formula allows you to calculate the area of any triangle given the length of the three sides.
        //Write a method that takes the length of the three sides and return the area of the specified triangle.
        //Area=s√(s−a)(s−b)(s−c) where s=(a+b+c)/2.​
        public static double HeronFormula(double sideA, double sideB, double sideC)
        {
            //declare s=(a+b+c)/2
            double s = (sideA + sideB + sideC) / 2;
            //declare Area=s√(s−a)(s−b)(s−c)
            double Area = (s - sideA) * (s - sideB) * (s - sideC);
            return Area;
        }


        // Mohamed Abdulkadir 301469737
        /*3.Write a method called ConvertFahrenheitToCelsius that takes a double argument.
         * The method will calculate and return the Celsius equivalent of the argument.
         * [C=(F−32)*5/9].
         */

        public static double ConvertFahrenheitToCelsius(double degrees)
        {
            double celsius;
            double difference;
            // Subtract 32 from the Fahrenheit temperature
            difference = degrees - 32;

            // Multiply the difference by 5/9 to convert it to Celsius
            celsius = difference * 5 / 9;

            // Return the Celsius temperature
            return celsius;
        }


        // Mohamed Abdulkadir 301469737
        /*4.Write a method called ConvertCelsiusToKelvin that takes a double argument.
         * The method will calculate and return the Kelvin equivalent of the argument.
         * [K=C+273.15]. In your main call this method three times with arguments -196, 0 
         * and 100 respectively and display the results.
         */
        
        public static double ConvertCelsiusToKelvin(double degrees)
        {
            // Declare a variable to hold the Kelvin value
            double kelvin;

            // Add 273.15 to the Celsius temperature to get the Kelvin value
            kelvin = degrees + 273.15;

            // Return the calculated Kelvin value
            return kelvin;
        }

        // Mohamed Abdulkadir 301469737
        //5.Write a method call ConvertFahrenheitToKelvin that takes a double argument.
        //The method will calculate and return the Kelvin equivalent of the argument.
        //[DO NOT RE-CODE THIS METHOD. Use the two previous methods to assist in your computation].
        //In your main call this method three times and display the results.
        public static double ConvertFahrenheitToKelvin(double degrees)
        {
            // Declare a variable to hold the Celsius value
            double celsius;

            // Declare a variable to hold the Kelvin value
            double kelvin;

            // Convert the Fahrenheit value to Celsius first
            celsius = ConvertFahrenheitToCelsius(degrees);

            // Convert the Celsius value to Kelvin
            kelvin = ConvertCelsiusToKelvin(celsius);

            // Return the calculated Kelvin value
            return kelvin;
        }
    }
}
