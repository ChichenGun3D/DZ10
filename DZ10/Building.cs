using System;

namespace BuildingApp
{
    public class Building
    {
        private static int lastBuildingNumber = 0;

        private string buildingNumber;
        private double height;
        private int floors;
        private int apartments;
        private int entrances;

        internal Building(double height, int floors, int apartments, int entrances)
        {
            buildingNumber = GenerateBuildingNumber();
            this.height = height;
            this.floors = floors;
            this.apartments = apartments;
            this.entrances = entrances;
        }

        private static string GenerateBuildingNumber()
        {
            lastBuildingNumber++;
            return lastBuildingNumber.ToString();
        }

        public void SetData(double height, int floors, int apartments, int entrances)
        {
            this.height = height;
            this.floors = floors;
            this.apartments = apartments;
            this.entrances = entrances;
        }

        public string GetBuildingNumber()
        {
            return buildingNumber;
        }

        public double GetHeight()
        {
            return height;
        }

        public int GetFloors()
        {
            return floors;
        }

        public int GetApartments()
        {
            return apartments;
        }

        public int GetEntrances()
        {
            return entrances;
        }

        public double GetFloorHeight()
        {
            if (floors == 0) return 0;
            return height / floors;
        }

        public double GetApartmentsPerEntrance()
        {
            if (entrances == 0) return 0;
            return (double)apartments / entrances;
        }

        public double GetApartmentsPerFloor()
        {
            if (floors == 0) return 0;
            return (double)apartments / floors;
        }

        public void PrintInfo()
        {
            Console.WriteLine("--- Информация о здании ---");
            Console.WriteLine($"Уникальный номер здания: {buildingNumber}");
            Console.WriteLine($"Высота: {height} м");
            Console.WriteLine($"Этажность: {floors}");
            Console.WriteLine($"Количество квартир: {apartments}");
            Console.WriteLine($"Количество подъездов: {entrances}");
            Console.WriteLine($"Высота этажа: {GetFloorHeight():F2} м");
            Console.WriteLine($"Квартир в подъезде: {GetApartmentsPerEntrance():F2}");
            Console.WriteLine($"Квартир на этаже: {GetApartmentsPerFloor():F2}");
        }
    }
}
