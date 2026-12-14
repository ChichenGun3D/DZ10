using System;

namespace DZ10
{
    public class Rational
    {
        // Поля: числитель и знаменатель
        private int _numerator;
        private int _denominator;

        public int Numerator => _numerator;
        public int Denominator => _denominator;

        // Конструктор с нормализацией дроби
        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new DivideByZeroException("Знаменатель не может быть равен нулю.");

            // Нормализация знака
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            int gcd = Gcd(Math.Abs(numerator), denominator);
            _numerator = numerator / gcd;
            _denominator = denominator / gcd;
        }

        // Конструктор по умолчанию (0/1)
        public Rational() : this(0, 1) { }

        // Конструктор из целого числа
        public Rational(int value) : this(value, 1) { }

        private static int Gcd(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a == 0 ? 1 : a;
        }

        // === Операторы сравнения ===

        public static bool operator ==(Rational left, Rational right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;

            return left._numerator == right._numerator
                && left._denominator == right._denominator;
        }

        public static bool operator !=(Rational left, Rational right)
        {
            return !(left == right);
        }

        public static bool operator <(Rational left, Rational right)
        {
            if (left is null || right is null)
                throw new ArgumentNullException("Операнд сравнения не может быть null.");

            return (long)left._numerator * right._denominator < (long)right._numerator * left._denominator;
        }

        public static bool operator >(Rational left, Rational right)
        {
            if (left is null || right is null)
                throw new ArgumentNullException("Операнд сравнения не может быть null.");

            return (long)left._numerator * right._denominator > (long)right._numerator * left._denominator;
        }

        public static bool operator <=(Rational left, Rational right)
        {
            return left < right || left == right;
        }

        public static bool operator >=(Rational left, Rational right)
        {
            return left > right || left == right;
        }

        // === Equals и GetHashCode ===

        public override bool Equals(object obj)
        {
            if (obj is Rational other)
                return this == other;

            return false;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (_numerator * 397) ^ _denominator;
            }
        }

        // === Арифметические операторы ===

        public static Rational operator +(Rational a, Rational b)
        {
            if (a is null || b is null) throw new ArgumentNullException();
            return new Rational(a._numerator * b._denominator + b._numerator * a._denominator,
                                a._denominator * b._denominator);
        }

        public static Rational operator -(Rational a, Rational b)
        {
            if (a is null || b is null) throw new ArgumentNullException();
            return new Rational(a._numerator * b._denominator - b._numerator * a._denominator,
                                a._denominator * b._denominator);
        }

        public static Rational operator *(Rational a, Rational b)
        {
            if (a is null || b is null) throw new ArgumentNullException();
            return new Rational(a._numerator * b._numerator, a._denominator * b._denominator);
        }

        public static Rational operator /(Rational a, Rational b)
        {
            if (a is null || b is null) throw new ArgumentNullException();
            if (b._numerator == 0) throw new DivideByZeroException("Деление на ноль.");
            return new Rational(a._numerator * b._denominator, a._denominator * b._numerator);
        }

        // Оператор % (остаток от деления дробей)
        public static Rational operator %(Rational a, Rational b)
        {
            if (a is null || b is null) throw new ArgumentNullException();
            if (b._numerator == 0) throw new DivideByZeroException("Деление на ноль.");

            // a % b = a - (int)(a / b) * b
            Rational quotient = a / b;
            int trunc = (int)quotient;
            return a - b * new Rational(trunc, 1);
        }

        // === Унарные операторы ++ и -- ===

        public static Rational operator ++(Rational a)
        {
            if (a is null) throw new ArgumentNullException();
            return a + new Rational(1, 1);
        }

        public static Rational operator --(Rational a)
        {
            if (a is null) throw new ArgumentNullException();
            return a - new Rational(1, 1);
        }

        // === Операторы преобразования типов ===

        // Rational -> float
        public static implicit operator float(Rational r)
        {
            if (r is null) throw new ArgumentNullException();
            return (float)r._numerator / r._denominator;
        }

        // float -> Rational
        public static explicit operator Rational(float value)
        {
            // Преобразуем float в рациональную дробь с точностью 1e6
            int den = 1000000;
            int num = (int)Math.Round(value * den);
            return new Rational(num, den);
        }

        // Rational -> int (целая часть)
        public static explicit operator int(Rational r)
        {
            if (r is null) throw new ArgumentNullException();
            return r._numerator / r._denominator;
        }

        // int -> Rational
        public static implicit operator Rational(int value)
        {
            return new Rational(value, 1);
        }

        // === ToString ===

        public override string ToString()
        {
            if (_denominator == 1)
                return _numerator.ToString();
            return $"{_numerator}/{_denominator}";
        }
    }
}