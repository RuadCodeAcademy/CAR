using CARCerime.Models;
using Microsoft.AspNetCore.Mvc;

namespace CARCerime.Controllers
{
    public class CarController:Controller
    {
        List<Car> cars;
        public CarController()
        {
            // Car modelindən istifadə edərək siyahı yaratmaq
            cars = new List<Car>
{
    new Car
    {
        Id = 1,
        Model = "Mercedes-Benz E200",
        Year = 2022,
        OwnerName = "Əli Məmmədov",
        Passport = "AA1234567",
        PassengerCount = 5,
        Fuel = "Benzin",
        TotalPoint = 10.5m
    },
    new Car
    {
        Id = 2,
        Model = "BMW 530i",
        Year = 2021,
        OwnerName = "Vüqar Həsənov",
        Passport = "AZE9876543",
        PassengerCount = 5,
        Fuel = "Hybrid",
        TotalPoint = 0
    },
    new Car
    {
        Id = 3,
        Model = "Tesla Model 3",
        Year = 2023,
        OwnerName = "Leyla Əliyeva",
        Passport = "AA0000001",
        PassengerCount = 5,
        Fuel = "Electric",
        TotalPoint = 3.0m
    }
};
        }
        public IActionResult Index()
        {
            return View(cars);
        }
    }
}
