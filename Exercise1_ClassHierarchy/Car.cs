using System;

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
