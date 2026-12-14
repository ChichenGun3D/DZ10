using System.Collections;

namespace DZ10.Building
{
    public class Creator
    {
        private static readonly Hashtable _storage = new Hashtable();
        private static int _counter = 1000;

        // Закрытый конструктор
        private Creator() { }

        private static string GenerateNumber()
        {
            _counter++;
            return $"BLD-{_counter}";
        }

        public static string CreateBuild(string address)
        {
            string number = GenerateNumber();
            var building = new Building(number, address);
            _storage.Add(number, building);
            return number;
        }

        public static string CreateBuild(string address, decimal area, int floors)
        {
            string number = GenerateNumber();
            var building = new Building(number, address, area, floors);
            _storage.Add(number, building);
            return number;
        }

        public static Building GetBuilding(string cadastralNumber)
        {
            if (string.IsNullOrEmpty(cadastralNumber) || !_storage.ContainsKey(cadastralNumber))
                return null;

            return (Building)_storage[cadastralNumber];
        }

        public static bool RemoveBuilding(string cadastralNumber)
        {
            if (string.IsNullOrEmpty(cadastralNumber) || !_storage.ContainsKey(cadastralNumber))
                return false;

            _storage.Remove(cadastralNumber);
            return true;
        }

        public static int Count => _storage.Count;
    }
}