using System;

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
