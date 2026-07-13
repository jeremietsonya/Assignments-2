using System;

namespace VehicleHierarchy
{
    // Base class of the hierarchy
    public class Vehicle
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        public Vehicle() { }

        public Vehicle(int id, string brand, string model, int year)
        {
            Id = id;
            Brand = brand;
            Model = model;
            Year = year;
        }

        public virtual void Start()
        {
            Console.WriteLine($"{Brand} {Model} is starting...");
        }

        public virtual string GetInfo()
        {
            return $"[{Id}] {Year} {Brand} {Model}";
        }
    }
}

namespace VehicleHierarchy
{
    // Car inherits from Vehicle
    public class Car : Vehicle
    {
        public int NumberOfDoors { get; set; }
        public string FuelType { get; set; }

        public Car() { }

        public Car(int id, string brand, string model, int year, int doors, string fuelType)
            : base(id, brand, model, year)
        {
            NumberOfDoors = doors;
            FuelType = fuelType;
        }

        public override void Start()
        {
            Console.WriteLine($"Car {Brand} {Model} starts with a key ignition.");
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | Doors: {NumberOfDoors}, Fuel: {FuelType}";
        }
    }
}

namespace VehicleHierarchy
{
    // Motorcycle inherits from Vehicle
    public class Motorcycle : Vehicle
    {
        public bool HasSidecar { get; set; }

        public Motorcycle() { }

        public Motorcycle(int id, string brand, string model, int year, bool hasSidecar)
            : base(id, brand, model, year)
        {
            HasSidecar = hasSidecar;
        }

        public override void Start()
        {
            Console.WriteLine($"Motorcycle {Brand} {Model} starts with a kick-start.");
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | Sidecar: {(HasSidecar ? "Yes" : "No")}";
        }
    }
}

namespace VehicleHierarchy
{
    // ElectricCar inherits from Car (third level of the hierarchy)
    public class ElectricCar : Car
    {
        public int BatteryCapacityKWh { get; set; }
        public int RangeKm { get; set; }

        public ElectricCar() { }

        public ElectricCar(int id, string brand, string model, int year, int doors,
                           int batteryCapacityKWh, int rangeKm)
            : base(id, brand, model, year, doors, "Electric")
        {
            BatteryCapacityKWh = batteryCapacityKWh;
            RangeKm = rangeKm;
        }

        public override void Start()
        {
            Console.WriteLine($"Electric car {Brand} {Model} starts silently at the push of a button.");
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | Battery: {BatteryCapacityKWh} kWh, Range: {RangeKm} km";
        }
    }
}