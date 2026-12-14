using System;
using System.Collections.Generic;
using System.Linq;

namespace DZ10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Задача 1: Розыгрыш участников мероприятий ===\n");

            var students = FileHelper.ReadStudents();
            var lastEvents = FileHelper.ReadLastEvents(students);

            var manager = new EventManager();
            manager.UpdateStats(students, lastEvents);

            // Показываем статистику «халявщиков»
            Console.WriteLine("Статистика пропусков (последние 3 мероприятия):");
            foreach (var s in students)
            {
                string tag = s.MissedLastThree >= 3 ? " [ХАЛЯВЩИК — повышенный шанс]" : "";
                Console.WriteLine($"  {s.Name} ({s.Group}) — пропусков: {s.MissedLastThree}{tag}");
            }
            Console.WriteLine();

            // Ввод мероприятия
            Console.Write("Название мероприятия: ");
            string title = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(title)) title = "Без названия";

            Console.Write("Дата мероприятия (дд.мм.гггг): ");
            string dateStr = Console.ReadLine()?.Trim();
            if (!DateTime.TryParse(dateStr, out DateTime date))
            {
                Console.WriteLine("Некорректная дата, используется сегодняшняя.");
                date = DateTime.Today;
            }

            var groups = students.Select(s => s.Group).Distinct().ToList();
            if (groups.Count < 2)
            {
                Console.WriteLine("Недостаточно групп для проведения мероприятия (нужно минимум 2).");
                return;
            }

            Console.Write("Сколько участников нужно от каждой группы? ");
            if (!int.TryParse(Console.ReadLine(), out int perGroup) || perGroup <= 0)
            {
                Console.WriteLine("Некорректное число, используется 1.");
                perGroup = 1;
            }

            var required = groups.ToDictionary(g => g, g => perGroup);

            // Желающие участвовать (доп. условие)
            var willing = new List<Student>();
            Console.WriteLine("\nДополнительно: есть ли желающие участвовать добровольно?");
            Console.Write("Добавить желающих? (y/n): ");
            if ((Console.ReadLine() ?? "").Trim().ToLower() == "y")
            {
                while (true)
                {
                    Console.Write("Введите имя студента (или Enter для завершения): ");
                    string name = Console.ReadLine()?.Trim();
                    if (string.IsNullOrEmpty(name)) break;

                    var st = students.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                    if (st == null)
                    {
                        Console.WriteLine("  Студент не найден.");
                    }
                    else if (willing.Contains(st))
                    {
                        Console.WriteLine("  Уже в списке желающих.");
                    }
                    else
                    {
                        willing.Add(st);
                        Console.WriteLine($"  {st} добавлен как желающий.");
                    }
                }
            }

            // Розыгрыш
            var ev = new Event(title, date, required);
            var selected = manager.Draw(students, required, willing);
            foreach (var s in selected)
                ev.AddSelected(s);

            Console.WriteLine("\n=== Результаты розыгрыша ===");
            Console.WriteLine($"Мероприятие: «{ev.Title}» на {ev.Date:dd.MM.yyyy}");
            Console.WriteLine($"Выбрано участников: {ev.Selected.Count}");
            foreach (var s in ev.Selected)
                Console.WriteLine($"  {s}");

            // Запись в файл
            FileHelper.AppendEvent(ev);
            Console.WriteLine($"\nРезультаты дописаны в файл {FileHelper.HistoryFile}.");
        }
    }
}
