using System;
using System.Collections.Generic;
namespace FleetSystem
{
    class Program
    {
        static void Main()
        {
            Fleet fleet = new Fleet();
            int choice = -1;

            while (choice != 0)
            {
                Console.WriteLine();
                Console.WriteLine("1. Добавить транспорт");
                Console.WriteLine("2. Удалить транспорт");
                Console.WriteLine("3. Показать автопарк и фильтры");
                Console.WriteLine("4. Запланировать поездку");
                Console.WriteLine("5. Изменить статус ремонта");
                Console.WriteLine("6. Отчёт за день");
                Console.WriteLine("0. Выход");
                Console.WriteLine("Команда: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        fleet.AddVehicle();
                        break;
                    case 2:
                        fleet.RemoveVehicle();
                        break;
                    case 3:
                        fleet.ShowVehicles();
                        break;
                    case 4:
                        fleet.PlanTrip();
                        break;
                    case 5:
                        fleet.ChangeRepairStatus();
                        break;
                    case 6:
                        fleet.ShowDailyReport();
                        break;
                }
            }
        }
    }



    class Fleet
    {
        private List<Vehicle> vehicles;
        private List<Trip> trips;
        private int nextId;
        public Fleet()
        {
            this.vehicles = new List<Vehicle>();
            this.trips = new List<Trip>();
            this.nextId = 1;
        }
        public void AddVehicle()
        {
            Console.WriteLine("Тип: 1 — автомобиль, 2 — грузовик, 3 — автобус: ");
            int type = int.Parse(Console.ReadLine());
            Console.Write("Назначение: ");
            string purpose = Console.ReadLine();
            Console.Write("Расход топлива, л/100 км: ");
            decimal fuel = decimal.Parse(Console.ReadLine());
            Console.Write("Вместимость (пассажиров без водителя или тонн груза): ");
            decimal capacity = decimal.Parse(Console.ReadLine());

            if (type == 1)
                this.vehicles.Add(new Car(this.nextId, purpose, fuel, capacity));
            else if (type == 2)
                this.vehicles.Add(new Truck(this.nextId, purpose, fuel, capacity));
            else
                this.vehicles.Add(new Bus(this.nextId, purpose, fuel, capacity));

            Console.WriteLine("Транспорт добавлен. ID: " + this.nextId);
            this.nextId++;
        }
        public void RemoveVehicle()
        {
            Vehicle selected = this.SelectVehicle();
            this.vehicles.Remove(selected);
            Console.WriteLine("Транспорт удалён.");
        }
        public void ShowVehicles()
        {
            Console.WriteLine("Фильтр: 0 — все, 1 — по типу, 2 — по загрузке: ");
            int filter = int.Parse(Console.ReadLine());
            string type = "";
            int loadFilter = 0;
            if (filter == 1)
            {
                Console.WriteLine("Введите Car, Truck или Bus: ");
                type = Console.ReadLine();
            }
            if (filter == 2)
            {
                Console.WriteLine("1 — пустой, 2 — частично загружен, 3 — полностью: ");
                loadFilter = int.Parse(Console.ReadLine());
            }
            foreach (Vehicle vehicle in this.vehicles)
            {
                if (filter == 1 && vehicle.Type != type)
                    continue;
                if (filter == 2 && loadFilter == 1 && vehicle.Load != 0)
                    continue;
                if (filter == 2 && loadFilter == 2
                    && (vehicle.Load == 0 || vehicle.Load == vehicle.Capacity))
                    continue;
                if (filter == 2 && loadFilter == 3 && vehicle.Load != vehicle.Capacity)
                    continue;
                Console.WriteLine("ID: " + vehicle.Id + ", тип: " + vehicle.Type);
                Console.WriteLine("Назначение: " + vehicle.Purpose);
                Console.WriteLine("Расход: " + vehicle.FuelPer100Km + " л/100 км");
                Console.WriteLine("Загрузка / вместимость: "
                    + vehicle.Load + " / " + vehicle.Capacity);
                Console.WriteLine("Износ: " + vehicle.Wear + "%");
                if (vehicle.InRepair)
                    Console.WriteLine("Статус: в ремонте");
                else
                    Console.WriteLine("Статус: в эксплуатации");
                Console.WriteLine();
            }
        }
        public void PlanTrip()
        {
            Vehicle selected = this.SelectVehicle();
            if (selected.InRepair)
            {
                Console.WriteLine("Транспорт находится в ремонте.");
                return;
            }
            Console.WriteLine("Дата (дд.мм.гггг): ");
            string date = Console.ReadLine();
            Console.Write("Откуда: ");
            string origin = Console.ReadLine();
            Console.Write("Куда: ");
            string destination = Console.ReadLine();
            Console.Write("Расстояние всей поездки, км: ");
            decimal distance = decimal.Parse(Console.ReadLine());
            Console.Write("Загрузка (пассажиров без водителя или тонн груза): ");
            decimal load = decimal.Parse(Console.ReadLine());
            decimal fuel = selected.CalculateFuel(distance);
            decimal wear = selected.CalculateWear(distance);
            selected.Load = load;
            selected.Wear += wear;
            int passengers = 0;
            decimal cargo = 0;
            if (selected.Type == "Truck")
                cargo = load;
            else
                passengers = (int)load;
            this.trips.Add(new Trip(selected.Id, date, origin + " — " + destination, distance, fuel, passengers, cargo));
            Console.WriteLine("Поездка выполнена.");
            Console.WriteLine("Расход топлива: " + fuel + " л");
            Console.WriteLine("Прирост износа: " + wear + " п.п.");
        }
        public void ChangeRepairStatus()
        {
            Vehicle selected = this.SelectVehicle();
            Console.Write("Статус: 1 — в ремонте, 2 — в эксплуатации: ");
            selected.InRepair = Console.ReadLine() == "1";
            Console.WriteLine("Статус изменён.");
        }
        public void ShowDailyReport()
        {
            Console.Write("Дата отчёта (дд.мм.гггг): ");
            string date = Console.ReadLine();
            decimal totalFuel = 0;
            int totalPassengers = 0;
            decimal totalCargo = 0;
            foreach (Trip trip in this.trips)
            {
                if (trip.Date == date)
                {
                    Console.WriteLine("Машина ID: " + trip.VehicleId);
                    Console.WriteLine("Маршрут: " + trip.Route);
                    Console.WriteLine("Расстояние: " + trip.Distance + " км");
                    Console.WriteLine("Топливо: " + trip.Fuel + " л");
                    Console.WriteLine("Пассажиры: " + trip.Passengers);
                    Console.WriteLine("Груз: " + trip.Cargo + " т");
                    Console.WriteLine();
                    totalFuel += trip.Fuel;
                    totalPassengers += trip.Passengers;
                    totalCargo += trip.Cargo;
                }
            }
            Console.WriteLine("всего топлива: " + totalFuel + " л");
            Console.WriteLine("всего пассажиров: " + totalPassengers);
            Console.WriteLine("всего груза: " + totalCargo + " т");
        }
        private Vehicle SelectVehicle()
        {
            Console.WriteLine("ID транспорта: ");
            int id = int.Parse(Console.ReadLine());
            foreach (Vehicle vehicle in this.vehicles)
            {
                if (vehicle.Id == id)
                    return vehicle;
            }
            return null;
        }
    }




    class Vehicle
    {
        private int id;
        private string type;
        private string purpose;
        private decimal fuelPer100Km;
        private decimal capacity;
        private decimal load;
        private decimal wear;
        private bool inRepair;
        public int Id
        {
            get { return this.id; }
            set { this.id = value; }
        }
        public string Type
        {
            get { return this.type; }
            set { this.type = value; }
        }
        public string Purpose
        {
            get { return this.purpose; }
            set { this.purpose = value; }
        }
        public decimal FuelPer100Km
        {
            get { return this.fuelPer100Km; }
            set { this.fuelPer100Km = value; }
        }
        public decimal Capacity
        {
            get { return this.capacity; }
            set { this.capacity = value; }
        }
        public decimal Load
        {
            get { return this.load; }
            set { this.load = value; }
        }
        public decimal Wear
        {
            get { return this.wear; }
            set { this.wear = value; }
        }
        public bool InRepair
        {
            get { return this.inRepair; }
            set { this.inRepair = value; }
        }
        public Vehicle(int id, string type, string purpose,
            decimal fuelPer100Km, decimal capacity)
        {
            this.id = id;
            this.type = type;
            this.purpose = purpose;
            this.fuelPer100Km = fuelPer100Km;
            this.capacity = capacity;
            this.load = 0;
            this.wear = 0;
            this.inRepair = false;
        }
        public decimal CalculateFuel(decimal distance)
        {
            return distance * this.fuelPer100Km / 100;
        }
        public decimal CalculateWear(decimal distance)
        {
            return distance / 1000;
        }
    }




    class Car : Vehicle
    {
        public Car(int id, string purpose, decimal fuelPer100Km, decimal capacity)
            : base(id, "Car", purpose, fuelPer100Km, capacity)
        {
        }
    }




    class Truck : Vehicle
    {
        public Truck(int id, string purpose, decimal fuelPer100Km, decimal capacity)
            : base(id, "Truck", purpose, fuelPer100Km, capacity)
        {
        }
    }




    class Bus : Vehicle
    {
        public Bus(int id, string purpose, decimal fuelPer100Km, decimal capacity)
            : base(id, "Bus", purpose, fuelPer100Km, capacity)
        {
        }
    }






    class Trip
    {
        private int vehicleId;
        private string date;
        private string route;
        private decimal distance;
        private decimal fuel;
        private int passengers;
        private decimal cargo;

        public int VehicleId
        {
            get { return this.vehicleId; }
            set { this.vehicleId = value; }
        }
        public string Date
        {
            get { return this.date; }
            set { this.date = value; }
        }
        public string Route
        {
            get { return this.route; }
            set { this.route = value; }
        }
        public decimal Distance
        {
            get { return this.distance; }
            set { this.distance = value; }
        }
        public decimal Fuel
        {
            get { return this.fuel; }
            set { this.fuel = value; }
        }
        public int Passengers
        {
            get { return this.passengers; }
            set { this.passengers = value; }
        }
        public decimal Cargo
        {
            get { return this.cargo; }
            set { this.cargo = value; }
        }

        public Trip(int vehicleId, string date, string route,
            decimal distance, decimal fuel, int passengers, decimal cargo)
        {
            this.vehicleId = vehicleId;
            this.date = date;
            this.route = route;
            this.distance = distance;
            this.fuel = fuel;
            this.passengers = passengers;
            this.cargo = cargo;
        }
    }
}
