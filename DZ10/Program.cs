using System;

namespace DZ10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Упражнение 12.2: Класс рациональных чисел ===\n");

            Rational a = new Rational(1, 2);
            Rational b = new Rational(1, 3);
            Rational c = new Rational(2, 4); // должна нормализоваться в 1/2

            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");
            Console.WriteLine($"c = {c} (нормализовано)\n");

            // Сравнение
            Console.WriteLine($"a == c: {a == c}  (ожидается True)");
            Console.WriteLine($"a != b: {a != b}  (ожидается True)");
            Console.WriteLine($"a < b:  {a < b}   (ожидается False)");
            Console.WriteLine($"a > b:  {a > b}   (ожидается True)");
            Console.WriteLine($"a <= b: {a <= b}  (ожидается False)");
            Console.WriteLine($"a >= b: {a >= b}  (ожидается True)");
            Console.WriteLine($"a.Equals(c): {a.Equals(c)}  (ожидается True)\n");

            // Арифметика
            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"a * b = {a * b}");
            Console.WriteLine($"a / b = {a / b}");
            Console.WriteLine($"a % b = {a % b}\n");

            // ++ и --
            Rational d = new Rational(3, 4);
            Console.WriteLine($"d = {d}");
            Console.WriteLine($"++d = {++d}");
            Console.WriteLine($"--d = {--d}\n");

            // Преобразование типов
            float f = a;             // implicit Rational -> float
            Rational fromFloat = (Rational)0.75f; // explicit float -> Rational
            int i = (int)new Rational(7, 2);      // explicit Rational -> int
            Rational fromInt = 5;    // implicit int -> Rational

            Console.WriteLine($"Rational 1/2 -> float: {f}");
            Console.WriteLine($"float 0.75 -> Rational: {fromFloat}");
            Console.WriteLine($"Rational 7/2 -> int: {i}");
            Console.WriteLine($"int 5 -> Rational: {fromInt}");
        }
    }
}
