using System;

namespace DZ10
{
    public class Complex
    {
        private double _real;
        private double _imaginary;

        public double Real => _real;
        public double Imaginary => _imaginary;

        public Complex(double real, double imaginary)
        {
            _real = real;
            _imaginary = imaginary;
        }

        public Complex() : this(0, 0) { }

        // Оператор сложения
        public static Complex operator +(Complex a, Complex b)
        {
            if (a is null || b is null) throw new ArgumentNullException();
            return new Complex(a._real + b._real, a._imaginary + b._imaginary);
        }

        // Оператор вычитания
        public static Complex operator -(Complex a, Complex b)
        {
            if (a is null || b is null) throw new ArgumentNullException();
            return new Complex(a._real - b._real, a._imaginary - b._imaginary);
        }

        // Оператор умножения
        public static Complex operator *(Complex a, Complex b)
        {
            if (a is null || b is null) throw new ArgumentNullException();
            double real = a._real * b._real - a._imaginary * b._imaginary;
            double imag = a._real * b._imaginary + a._imaginary * b._real;
            return new Complex(real, imag);
        }

        // Равенство
        public static bool operator ==(Complex a, Complex b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;

            const double eps = 1e-9;
            return Math.Abs(a._real - b._real) < eps
                && Math.Abs(a._imaginary - b._imaginary) < eps;
        }

        public static bool operator !=(Complex a, Complex b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is Complex other)
                return this == other;

            return false;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (_real.GetHashCode() * 397) ^ _imaginary.GetHashCode();
            }
        }

        // Ввод комплексного числа с клавиатуры
        public static Complex ReadFromConsole(string name)
        {
            Console.WriteLine($"Введите комплексное число {name}:");
            double real = ReadDouble("  Действительная часть: ");
            double imaginary = ReadDouble("  Мнимая часть: ");
            return new Complex(real, imaginary);
        }

        private static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out double value))
                    return value;

                Console.WriteLine("  Ошибка: введите корректное число (например, 3,5 или -2).");
            }
        }

        public override string ToString()
        {
            if (_imaginary >= 0)
                return $"{_real} + {_imaginary}i";
            else
                return $"{_real} - {Math.Abs(_imaginary)}i";
        }
    }
}