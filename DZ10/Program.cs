using System;
using System.Collections.Generic;

namespace DZ10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Задача 2: Слежение за интересующими событиями ===\n");

            // Создаём не менее трёх человек с разными увлечениями
            var people = new List<Person>
            {
                new Person("Иван", "Концерты", "Обязательно пойду на концерт!"),
                new Person("Мария", "Книги", "Уже предзаказала новинку!"),
                new Person("Алексей", "Футбол", "Пойду смотреть матч с друзьями!"),
                new Person("Ольга", "Сериалы", "Буду смотреть новую серию в день выхода!")
            };

            var notifier = new EventNotifier();

            foreach (var p in people)
            {
                notifier.AddPerson(p);
                // Подписываем каждую персону на событие
                notifier.OnHobbyEvent += (person, eventName) => person.React(eventName);
            }

            Console.WriteLine("Список людей и их увлечений:");
            foreach (var p in people)
                Console.WriteLine($"  {p}");
            Console.WriteLine();

            // Заранее определённый список событий (можно также ввести вручную)
            var availableEvents = new List<string>
            {
                "Выход сериала",
                "Концерт",
                "Книги",
                "Футбол",
                "Выставка",
                "Сериалы"
            };

            Console.WriteLine("Доступные события (можно выбрать номер или ввести своё):");
            for (int i = 0; i < availableEvents.Count; i++)
                Console.WriteLine($"  {i + 1}. {availableEvents[i]}");
            Console.WriteLine();

            while (true)
            {
                Console.WriteLine("Введите название события (или 'exit' для выхода, 'list' для списка):");
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                    continue;

                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;

                if (input.Equals("list", StringComparison.OrdinalIgnoreCase))
                {
                    for (int i = 0; i < availableEvents.Count; i++)
                        Console.WriteLine($"  {i + 1}. {availableEvents[i]}");
                    Console.WriteLine();
                    continue;
                }

                // Если введён номер из списка — подставляем событие
                if (int.TryParse(input, out int num) && num >= 1 && num <= availableEvents.Count)
                {
                    input = availableEvents[num - 1];
                }

                // Уведомляем о событии
                notifier.Notify(input);
                Console.WriteLine();
            }

            Console.WriteLine("Программа завершена.");
        }
    }
}
