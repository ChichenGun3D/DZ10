using BuildingApp;
using BuildingLibrary;
using System;

namespace BuildingTestApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите высоту здания 1 (м): ");
            double height1 = double.Parse(Console.ReadLine());
            Console.Write("Введите количество этажей: ");
            int floors1 = int.Parse(Console.ReadLine());
            Console.Write("Введите количество квартир: ");
            int apartments1 = int.Parse(Console.ReadLine());
            Console.Write("Введите количество подъездов: ");
            int entrances1 = int.Parse(Console.ReadLine());

            string id1 = Creator.CreateBuild(height1, floors1, apartments1, entrances1);
            Console.WriteLine($"\nСоздано здание с номером: {id1}\n");

            Building building1 = Creator.GetBuilding(id1);
            building1.PrintInfo();

            Console.WriteLine("\n----------------------------------------\n");

            Console.Write("Введите высоту здания 2 (м): ");
            double height2 = double.Parse(Console.ReadLine());
            Console.Write("Введите количество этажей: ");
            int floors2 = int.Parse(Console.ReadLine());
            Console.Write("Введите количество квартир: ");
            int apartments2 = int.Parse(Console.ReadLine());
            Console.Write("Введите количество подъездов: ");
            int entrances2 = int.Parse(Console.ReadLine());

            string id2 = Creator.CreateBuild(height2, floors2, apartments2, entrances2);
            Console.WriteLine($"\nСоздано здание с номером: {id2}\n");

            Building building2 = Creator.GetBuilding(id2);
            building2.PrintInfo();

            Console.WriteLine("\n----------------------------------------\n");

            Console.WriteLine($"Удаляем здание с номером {id1}...");
            if (Creator.DeleteBuilding(id1))
            {
                Console.WriteLine("Здание успешно удалено.");
            }
            else
            {
                Console.WriteLine("Здание не найдено.");
            }

            Console.WriteLine("\nПроверка: пытаемся получить данные удаленного здания...");
            Building deletedBuilding = Creator.GetBuilding(id1);
            if (deletedBuilding == null)
            {
                Console.WriteLine("Здание действительно удалено (объект равен null).");
            }

            Console.ReadKey();
        }
    }
}