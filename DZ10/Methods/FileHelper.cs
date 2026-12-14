using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace DZ10
{
    public static class FileHelper
    {
        public const string StudentsFile = "students.txt";
        public const string HistoryFile = "events_history.txt";

        // Создание файла студентов с тестовыми данными, если его нет
        public static void EnsureStudentsFile()
        {
            if (!File.Exists(StudentsFile))
            {
                var lines = new[]
                {
                    "Иванов Иван;Группа А",
                    "Петров Петр;Группа А",
                    "Сидоров Сидор;Группа А",
                    "Кузнецова Анна;Группа Б",
                    "Смирнов Алексей;Группа Б",
                    "Волкова Мария;Группа Б",
                    "Морозов Дмитрий;Группа В",
                    "Новикова Ольга;Группа В",
                    "Федоров Николай;Группа В",
                    "Соколова Елена;Группа В"
                };
                File.WriteAllLines(StudentsFile, lines, Encoding.UTF8);
            }
        }

        // Чтение всех студентов
        public static List<Student> ReadStudents()
        {
            EnsureStudentsFile();
            var students = new List<Student>();

            foreach (var line in File.ReadAllLines(StudentsFile, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(';');
                if (parts.Length >= 2)
                    students.Add(new Student(parts[0].Trim(), parts[1].Trim()));
            }

            return students;
        }

        // Чтение истории мероприятий (последние 3) для расчёта "халявщиков"
        public static Queue<Event> ReadLastEvents(List<Student> allStudents)
        {
            var queue = new Queue<Event>();
            if (!File.Exists(HistoryFile)) return queue;

            var allLines = File.ReadAllLines(HistoryFile, Encoding.UTF8);
            var events = new List<Event>();

            Event current = null;
            foreach (var line in allLines)
            {
                if (line.StartsWith("Дата:"))
                {
                    if (current != null) events.Add(current);
                    var parts = line.Split('|');
                    DateTime date = DateTime.Parse(parts[1].Trim());
                    current = new Event("", date, new Dictionary<string, int>());
                }
                else if (line.StartsWith("Мероприятие:") && current != null)
                {
                    current = new Event(line.Replace("Мероприятие:", "").Trim(), current.Date, new Dictionary<string, int>());
                }
                else if (line.StartsWith("Участник:") && current != null)
                {
                    string name = line.Replace("Участник:", "").Trim();
                    var st = allStudents.FirstOrDefault(s => s.Name == name);
                    if (st != null) current.AddSelected(st);
                }
            }
            if (current != null) events.Add(current);

            // Берём последние 3
            foreach (var ev in events.Skip(Math.Max(0, events.Count - 3)))
                queue.Enqueue(ev);

            return queue;
        }

        // Запись мероприятия в файл истории
        public static void AppendEvent(Event ev)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Дата: {ev.Date:dd.MM.yyyy} | Мероприятие: {ev.Title}");
            foreach (var s in ev.Selected)
                sb.AppendLine($"  Участник: {s.Name} | Группа: {s.Group}");
            sb.AppendLine("---");
            File.AppendAllText(HistoryFile, sb.ToString(), Encoding.UTF8);
        }
    }
}
