using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TOD
{
    // T028: CarRepository - Enumerate, validate, and list car files
    class CarRepository
    {
        private readonly string carsPath;
        private List<CarAsset> cars = new List<CarAsset>();
        
        public CarRepository(string carsPath)
        {
            this.carsPath = carsPath;
            LoadCars();
        }
        
        private void LoadCars()
        {
            if (!Directory.Exists(carsPath))
            {
                Console.WriteLine($"Warning: Cars directory not found: {carsPath}");
                return;
            }
            
            var carFiles = Directory.GetFiles(carsPath, "*.car");
            
            foreach (var file in carFiles)
            {
                var car = CarParser.Parse(file);
                if (car != null)
                {
                    cars.Add(car);
                }
                else
                {
                    Console.WriteLine($"Warning: Invalid car file skipped: {Path.GetFileName(file)}");
                }
            }
        }
        
        public string[] ListCarNames()
        {
            return cars.Select(c => c.Name).ToArray();
        }
        
        public CarAsset GetCar(string name)
        {
            return cars.FirstOrDefault(c => c.Name == name);
        }
        
        public CarAsset GetDefaultCar()
        {
            // Return first car or create a simple default
            if (cars.Count > 0)
                return cars[0];
            
            return new CarAsset
            {
                Name = "default",
                Width = 3,
                Height = 1,
                SpriteRows = new[] { "000" },
                Meta = new Dictionary<string, string>()
            };
        }
        
        public int Count => cars.Count;
    }
}
