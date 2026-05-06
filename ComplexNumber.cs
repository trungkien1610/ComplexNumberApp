using System;

namespace ComplexNumberApp
{
    public class ComplexNumber
    {
        public double Real { get; set; }
        public double Imaginary { get; set; }

        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public ComplexNumber Add(ComplexNumber other)  
        {
            return new ComplexNumber(Real + other.Real, Imaginary + other.Imaginary);
        }

        public ComplexNumber Subtract(ComplexNumber other)
        {
            return new ComplexNumber(Real - other.Real, Imaginary - other.Imaginary);
        }

        public ComplexNumber Multiply(ComplexNumber other)
        {
            double r = Real * other.Real - Imaginary * other.Imaginary;
            double i = Real * other.Imaginary + Imaginary * other.Real;
            return new ComplexNumber(r, i);
        }

        public override string ToString()
        {
            if (Imaginary == 0)
                return $"{Real}";
            if (Imaginary > 0)
                return $"{Real} + {Imaginary}i";
            return $"{Real} - {-Imaginary}i";
        }
    }
}