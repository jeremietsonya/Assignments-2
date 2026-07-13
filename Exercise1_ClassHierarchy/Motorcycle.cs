using System;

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
