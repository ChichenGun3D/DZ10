using System;
using System.Collections.Generic;

namespace DZ10
{
    public class EventNotifier
    {
        // Событие, на которое подписываются люди
        public event HobbyEventHandler OnHobbyEvent;

        // Список людей для проверки совпадения увлечения
        private readonly List<Person> _people = new List<Person>();

        public void AddPerson(Person person)
        {
            _people.Add(person);
        }

        // Пользователь вводит название события
        public void Notify(string eventName)
        {
            if (string.IsNullOrWhiteSpace(eventName))
            {
                Console.WriteLine("Событие не задано.");
                return;
            }

            Console.WriteLine($"\nСобытие: «{eventName}»");
            Console.WriteLine("Реакции людей, чьё увлечение совпало с событием:");

            bool found = false;
            foreach (var person in _people)
            {
                // Сравнение без учёта регистра и лишних пробелов
                if (string.Equals(person.Hobby.Trim(), eventName.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    // Вызов события (или напрямую реакцию)
                    OnHobbyEvent?.Invoke(person, eventName);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("  Ни у кого из людей это событие не совпало с увлечением.");
            }
        }
    }
}