using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operator
{
    public class Complex
    {
        public int Real { get; }
        public int Imaginary { get; }
        public double Modulus => Math.Sqrt(Real * Real + Imaginary * Imaginary);
        public double Argument => 1 / Math.Tan(Imaginary / Real);
        public static int Zero => 0;

        public Complex(int real, int imaginary)
        {
            this.Real = real;
            this.Imaginary = imaginary;
        }

        public override string ToString()
        {
            return $"({Real}, {Imaginary})";
        }

        public static Complex operator +(Complex lhs, Complex rhs)
        {
            int real = lhs.Real + rhs.Real;
            int imaginary = lhs.Imaginary + rhs.Imaginary;
            return new Complex(real, imaginary);
        }

        public static Complex operator -(Complex lhs, Complex rhs)
        {
            int real = lhs.Real - rhs.Real;
            int imaginary = lhs.Imaginary - rhs.Imaginary;
            return new Complex(real, imaginary);
        }

        public static bool operator ==(Complex lhs, Complex rhs)
        {
            return (lhs.Real == rhs.Real && lhs.Imaginary == rhs.Imaginary) ? true : false;
        }

        public static bool operator !=(Complex lhs, Complex rhs)
        {
            return (lhs.Real != rhs.Real && lhs.Imaginary != rhs.Imaginary) ? true : false;
        }

        public static Complex operator *(Complex lhs, Complex rhs)
        {
            int term1 = (lhs.Real * rhs.Real) - (lhs.Imaginary * rhs.Imaginary);
            int term2 = (lhs.Real * rhs.Imaginary) + (lhs.Imaginary * rhs.Real);
            return new Complex(term1, term2);
        }

        public static Complex operator -(Complex input)
        {
            int lhs = input.Real;
            int rhs = input.Imaginary;
            return new Complex(-lhs, -rhs);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Complex c0 = new Complex(-2, 3);
            Complex c1 = new Complex(-2, 3);
            Complex c2 = new Complex(1, -2);

            Console.WriteLine($"{c0}");
            Console.WriteLine(c1);
            Console.WriteLine(c2);

            Console.WriteLine($"{c1} + {c2} = {c1 + c2}");
            Console.WriteLine($"{c1} - {c2} = {c1 - c2}");
            Console.WriteLine($"{c1} x {c2} = {c1 * c2}");

            Complex c3 = c1 + c2;

            Console.WriteLine($"{c3} in polar form is {c3.Modulus:f2}cis({c3.Argument:f2})");
            Console.WriteLine($"{c3} in unary is {-c3})");

            Console.WriteLine($"{c0} {(c0 == c1 ? "=" : "!=")} {c1}");
            Console.WriteLine($"{c0} {(c0 == c2 ? "=" : "!=")} {c2}");
        }
    }
}
