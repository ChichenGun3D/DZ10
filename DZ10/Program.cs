using System;

namespace DZ10
{
    class Program
    {
        // Методы сравнения по разным полям
        private static int CompareByTitle(Book x, Book y)
        {
            return string.Compare(x.Title, y.Title, StringComparison.OrdinalIgnoreCase);
        }

        private static int CompareByAuthor(Book x, Book y)
        {
            return string.Compare(x.Author, y.Author, StringComparison.OrdinalIgnoreCase);
        }

        private static int CompareByPublisher(Book x, Book y)
        {
            return string.Compare(x.Publisher, y.Publisher, StringComparison.OrdinalIgnoreCase);
        }

        // Безопасное чтение непустой строки с клавиатуры
        private static string ReadNonEmpty(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(value))
                    return value.Trim();

                Console.WriteLine("  Ошибка: строка не может быть пустой. Попробуйте снова.");
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Домашнее задание 12.2: Сортировка книг через делегат ===\n");

            BookCollection collection = new BookCollection();

            Console.Write("Сколько книг вы хотите добавить? ");
            int count;
            while (!int.TryParse(Console.ReadLine(), out count) || count <= 0)
            {
                Console.Write("Введите положительное целое число: ");
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nКнига #{i + 1}:");
                string title = ReadNonEmpty("  Название: ");
                string author = ReadNonEmpty("  Автор: ");
                string publisher = ReadNonEmpty("  Издательство: ");

                collection.Add(new Book(title, author, publisher));
            }

            Console.WriteLine("\n=== Исходный список книг ===");
            collection.PrintAll();

            while (true)
            {
                Console.WriteLine("\nВыберите критерий сортировки:");
                Console.WriteLine("  1 — по названию");
                Console.WriteLine("  2 — по автору");
                Console.WriteLine("  3 — по издательству");
                Console.WriteLine("  0 — выход");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();
                if (choice == "0")
                    break;

                BookComparer comparer = null;

                switch (choice)
                {
                    case "1":
                        comparer = CompareByTitle;
                        break;
                    case "2":
                        comparer = CompareByAuthor;
                        break;
                    case "3":
                        comparer = CompareByPublisher;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте ещё раз.");
                        continue;
                }

                collection.Sort(comparer);

                Console.WriteLine($"\n=== Книги, отсортированные {(choice == "1" ? "по названию" : choice == "2" ? "по автору" : "по издательству")} ===");
                collection.PrintAll();
            }

            Console.WriteLine("\nПрограмма завершена.");
        }
    }
}