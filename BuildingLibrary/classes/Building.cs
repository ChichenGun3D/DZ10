namespace DZ10.Building
{
    public class Building
    {
        private string _cadastralNumber;
        private decimal _area;
        private int _floors;
        private string _address;

        public string CadastralNumber => _cadastralNumber;
        public decimal Area => _area;
        public int Floors => _floors;
        public string Address => _address;

        internal Building(string cadastralNumber, string address)
        {
            _cadastralNumber = cadastralNumber;
            _address = address;
            _area = 0m;
            _floors = 0;
        }

        internal Building(string cadastralNumber, string address, decimal area, int floors)
        {
            _cadastralNumber = cadastralNumber;
            _address = address;
            _area = area;
            _floors = floors;
        }

        public void FillData(string cadastralNumber, string address, decimal area, int floors)
        {
            _cadastralNumber = cadastralNumber;
            _address = address;
            _area = area;
            _floors = floors;
        }

        public override string ToString()
        {
            return $"Здание (№{_cadastralNumber}) | Адрес: {_address} | Площадь: {_area} кв.м | Этажей: {_floors}";
        }
    }
}