using System.Runtime.ConstrainedExecution;

namespace Project4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numberOfCourses = 5;
            double costPerCourse = 500;
            double fees = 0;

            Console.Write($"{numberOfCourses} courses @{costPerCourse:c}");
            CalculateTuitionFee(numberOfCourses, costPerCourse, ref fees);
            Console.WriteLine($" will cost {fees:c}");

            costPerCourse = 450;
            Console.Write($"{numberOfCourses} courses @{costPerCourse:c}");
            CalculateTuitionFee(numberOfCourses, costPerCourse, ref fees);
            Console.WriteLine($" will cost {fees:c}");

            numberOfCourses = 10;
            Console.Write($"{numberOfCourses} courses @{costPerCourse:c}");
            CalculateTuitionFee(numberOfCourses, costPerCourse, ref fees);
            Console.WriteLine($" will cost {fees:c}");

            costPerCourse = 350;
            Console.Write($"{numberOfCourses} courses @{costPerCourse:c}");
            CalculateTuitionFee(numberOfCourses, costPerCourse, ref fees);
            Console.WriteLine($" will cost {fees:c}");
            Console.WriteLine();

            int a = 10;
            int b = 15;
            int c;
            int d;
            SumDifference(a, b, out c, out d);
            Console.WriteLine($"a:{a}, b:{b},  sum:{c}, diff:{d}");
            a = 25;
            SumDifference(a, b, out c, out d);
            Console.WriteLine($"a:{a}, b:{b},  sum:{c}, diff:{d}");

            b = 25;
            SumDifference(a, b, out c, out d);
            Console.WriteLine($"a:{a}, b:{b},  sum:{c}, diff:{d}");
            Console.WriteLine();

            double sin;
            double cos;
            double tg;
            Console.WriteLine("   Angle  Sine     Cosine   Tangent");
            for (int i = 0; i < 100; i += 5)
            {
                Console.Write($"{i,7:f2}");
                CalculateTrigValues(i, out sin, out cos, out tg);
                Console.WriteLine($"{sin,9:f4} {cos,8:f4} {tg,8:f4}");
            }
            Console.WriteLine();

            double angle = 0.5;
            double s;
            double co;
            Console.WriteLine("   Angle  Sine     Cosine");
            for (int i = 0; i < 10; i++)
            {
                SineCosine(angle, out s, out co);
                Console.WriteLine($"{angle,7:f2} {s,8:f4} {co,8:f4}");
                angle += 0.01;
            }
            Console.WriteLine();

            double x1;
            double x2;
            Quadratic(12, 1, -6, out x1, out x2);
            Console.WriteLine($"equation 12x^2 + x -6 will have roots {x1:f3} and {x2:f3}");
        }

        //Dingpei Chen 301450285
        //1.Write a method CalculateTuitionFee(…).
        //This method will calculate and assign the required fees amount to the third argument.
        //[Fees = number of courses * cost per course + 15.25]. 
        public static double CalculateTuitionFee(int number, double cost, ref double fees)
        {
            fees = number * cost + 15.25;
            return fees;
        }

        // Mohamed Abdulkadir 301469737

        /*2.Write a method that takes four parameter of type int.
         * The method will assign the sum of the first two arguments to the
         * third and the difference of the first two to the fourth. 
         */

        public static void SumDifference(int a, int b, out int sum, out int diff)
        {
            // Calculate the sum of a and b and store it in sum
            sum = a + b;

            // Calculate the difference between a and b and store it in diff
            diff = a - b;
        }


        //Dingpei Chen 301450285
        //3.Write a method CalculateTrigValues(…).
        //The method will use the first argument to compute the values of the other three arguments.
        //Used the method, Math.Sin, Math.Cos and Math.Tan to compute the second to fourth arguments respectively. 
        //[Radians=Degrees×Math.PI/180].
        public static void CalculateTrigValues(int angle, out double sin, out double cos, out double tan)
        {
            // Convert angle from degrees to radians
            double radians = angle * (Math.PI / 180.0);

            // Calculate trigonometric values
            sin = Math.Sin(radians);
            cos = Math.Cos(radians);
            tan = Math.Tan(radians);
        }

        //Mohamed Abdulkadir 301469737:

        /*4.Write a method that takes three parameters of type double: the first represents an angle,
         * the other two represents the sine and cosine of the angle respectively.
         * The method must be able to change the actual value of the second and third argument. 
         */

        public static void SineCosine(double angle, out double s, out double co)
        {
            // Convert angle from degrees to radians
            double radians = angle * (Math.PI / 180.0);

            // Calculate trigonometric values
            s = Math.Sin(radians);
            co = Math.Cos(radians);
        }




        //Dingpei Chen 301450285
        //5.A quadratic equation is one in the form of ax2+bx+c = 0.
        //Normally, there are two solutions to such equations given by the expression
        //x=[-b±√(b^2-4ac)]/2a.The Write a method that takes five double arguments,
        //the first three represents a, b and c respectively and the last two the solutions to the equation.
        //[You can check your implementation, the quadratic equation 12x2+x-6 will yield solutions -0.750 & 0.667].
        public static void Quadratic(int a, int b, int c, out double sol1, out double sol2)
        {
            //calculate two different solutions by quadratic equation
            sol1 = (-b + Math.Sqrt(b * b - 4 * a * c)) / (2.0 * a);
            sol2 = (-b - Math.Sqrt(b * b - 4 * a * c)) / (2.0 * a);
        }
    }
}
