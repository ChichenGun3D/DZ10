using System;
using System.Collections.Generic;

namespace DZ10
{
    public class Event
    {
        public string Title { get; }
        public DateTime Date { get; }
        public Dictionary<string, int> RequiredPerGroup { get; }
        public List<Student> Selected { get; } = new List<Student>();

        public Event(string title, DateTime date, Dictionary<string, int> requiredPerGroup)
        {
            Title = title;
            Date = date;
            RequiredPerGroup = requiredPerGroup;
        }

        public void AddSelected(Student s)
        {
            Selected.Add(s);
        }

        public override string ToString()
        {
            return $"{Date:dd.MM.yyyy} | {Title} | Участников: {Selected.Count}";
        }
    }
}