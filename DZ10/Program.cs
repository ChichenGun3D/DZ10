using System;
using DZ10.Building;

namespace DZ10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ДЗ 11.2: Тестовый пример (использует BuildingLibrary.dll) ===\n");

            string bld1 = Creator.CreateBuild("г. Москва, ул. Ленина, д. 1");
            string bld2 = Creator.CreateBuild("г. Санкт-Петербург, Невский пр., д. 10", 4500.5m, 9);

            Console.WriteLine($"Создано здание 1: {bld1}");
            Console.WriteLine($"Создано здание 2: {bld2}");
            Console.WriteLine($"Всего объектов в хеш-таблице: {Creator.Count}\n");

            // Используем полное имя типа, так как Building совпадает с именем пространства имён
            DZ10.Building.Building building1 = Creator.GetBuilding(bld1);
            DZ10.Building.Building building2 = Creator.GetBuilding(bld2);

            Console.WriteLine("Информация о зданиях:");
            Console.WriteLine(building1);
            Console.WriteLine(building2);
            Console.WriteLine();

            Console.WriteLine($"Удаляем здание {bld1}...");
            bool removed = Creator.RemoveBuilding(bld1);
            Console.WriteLine(removed ? "Здание удалено из хеш-таблицы." : "Ошибка удаления.");
            Console.WriteLine($"Осталось объектов: {Creator.Count}\n");

            Console.WriteLine("Оставшееся здание:");
            Console.WriteLine(Creator.GetBuilding(bld2));
        }
    }
}
