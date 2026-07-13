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
