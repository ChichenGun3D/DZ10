namespace DZ10
{
    public class Student
    {
        public string Name { get; }
        public string Group { get; }
        public int MissedLastThree { get; set; } // сколько из последних 3 мероприятий пропустил

        public Student(string name, string group)
        {
            Name = name;
            Group = group;
            MissedLastThree = 0;
        }

        public override string ToString() => $"{Name} ({Group})";
    }
}