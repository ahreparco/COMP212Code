using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FractionLib
{
    public class Fraction
    {
        public int Top { get; }
        public int Bottom { get; }
        public Fraction(int top = 0, int bottom = 1)
            => (Top, Bottom) = (top, bottom);
        public Fraction(string top, string bottom)
        {
            int numerator = int.Parse(top);
            int denominator = int.Parse(bottom);
            this.Top = numerator;
            this.Bottom = denominator;
        }

        public static Fraction operator +(Fraction lhs, Fraction rhs)
            => new Fraction(lhs.Top * rhs.Bottom + rhs.Top * lhs.Bottom, lhs.Bottom * rhs.Bottom);
        public static Fraction operator -(Fraction lhs, Fraction rhs)
            => new Fraction(lhs.Top * rhs.Bottom - rhs.Top * lhs.Bottom, lhs.Bottom * rhs.Bottom);
        public static Fraction operator *(Fraction left, Fraction right)
            => new Fraction(left.Top * right.Top, left.Bottom * right.Bottom);
        public static Fraction operator /(Fraction left, Fraction right)
            => new Fraction(left.Top * right.Bottom, left.Bottom * right.Top);
        public override string ToString()
            => $"[{Top}, {Bottom}]";
        public void Deconstruct(out string top, out string bottom)
            => (top, bottom) = ($"{Top}", $"{Bottom}");
    }
}