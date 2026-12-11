using System;
using System.Collections;

namespace BuildingApp
{
    public class Creator
    {
        private static Hashtable _buildings = new Hashtable();

        private Creator()
        {
        }

        public static string CreateBuild(double height, int floors, int apartments, int entrances)
        {
            Building newBuilding = new Building(height, floors, apartments, entrances);
            string number = newBuilding.GetBuildingNumber();
            _buildings.Add(number, newBuilding);
            return number;
        }

        public static bool DeleteBuilding(string buildingNumber)
        {
            if (_buildings.ContainsKey(buildingNumber))
            {
                _buildings.Remove(buildingNumber);
                return true;
            }
            return false;
        }

        public static Building GetBuilding(string buildingNumber)
        {
            return (Building)_buildings[buildingNumber];
        }
    }
}