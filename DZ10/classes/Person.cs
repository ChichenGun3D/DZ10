using System;

namespace DZ10
{
    public class Person
    {
        public string Name { get; }
        public string Hobby { get; }
        public string Reaction { get; }

        public Person(string name, string hobby, string reaction)
        {
            Name = name;
            Hobby = hobby;
            Reaction = reaction;
        }

        // Реакция на событие, если оно совпадает с увлечением
        public void React(string eventName)
        {
            Console.WriteLine($"  {Name} (увлечение: {Hobby}) -> {Reaction}");
        }

        public override string ToString() => $"{Name} (увлечение: {Hobby})";
    }
}