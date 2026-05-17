using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp9
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Phone> phones = new List<Phone>
        {
            new Phone("iPhone 15", "Apple", 1200, new DateTime(2023,9,22)),
            new Phone("Galaxy S24", "Samsung", 1100, new DateTime(2024,1,15)),
            new Phone("Redmi Note 13", "Xiaomi", 350, new DateTime(2024,2,1)),
            new Phone("Nokia X20", "Nokia", 450, new DateTime(2021,6,10)),
            new Phone("Pixel 8", "Google", 800, new DateTime(2023,10,4)),
            new Phone("Motorola G54", "Motorola", 280, new DateTime(2023,8,12)),
            new Phone("Realme 11", "Realme", 500, new DateTime(2022,7,17)),
            new Phone("iPhone 11", "Apple", 600, new DateTime(2019,9,20))
        };

            Console.WriteLine("1. Total phones: " + phones.Count());

            Console.WriteLine("2. Phones with price >100: "
                + phones.Count(p => p.Price > 100));

            Console.WriteLine("3. Phones price 400-700: "
                + phones.Count(p => p.Price >= 400 && p.Price <= 700));

            string brand = "Apple";

            Console.WriteLine($"4. {brand} phones: "
                + phones.Count(p => p.Manufacturer == brand));

            Console.WriteLine("\n5. Cheapest phone:");
            phones.OrderBy(p => p.Price).First().Show();

            Console.WriteLine("6. Most expensive phone:");
            phones.OrderByDescending(p => p.Price).First().Show();

            Console.WriteLine("7. Oldest phone:");
            phones.OrderBy(p => p.ReleaseDate).First().Show();

            Console.WriteLine("8. Newest phone:");
            phones.OrderByDescending(p => p.ReleaseDate).First().Show();

            Console.WriteLine("9. Average price: "
                + phones.Average(p => p.Price));

            Console.WriteLine("\n10. Five most expensive:");

            foreach (var p in phones
                     .OrderByDescending(x => x.Price)
                     .Take(5))
            {
                p.Show();
            }
            Console.WriteLine("11. Five cheapest:");

            foreach (var p in phones
                     .OrderBy(x => x.Price)
                     .Take(5))
            {
                p.Show();
            }
            Console.WriteLine("12. Three oldest:");

            foreach (var p in phones
                     .OrderBy(x => x.ReleaseDate)
                     .Take(3))
            {
                p.Show();
            }

            Console.WriteLine("13. Three newest:");

            foreach (var p in phones
                     .OrderByDescending(x => x.ReleaseDate)
                     .Take(3))
            {
                p.Show();
            }
        }
    }
    class Phone
    {
        public string Name { get; set; }
        public string Manufacturer { get; set; }
        public double Price { get; set; }
        public DateTime ReleaseDate { get; set; }

        public Phone(string name, string manufacturer, double price, DateTime releaseDate)
        {
            Name = name;
            Manufacturer = manufacturer;
            Price = price;
            ReleaseDate = releaseDate;
        }
        public void Show()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Manufacturer: {Manufacturer}");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"Release date: {ReleaseDate.ToShortDateString()}");
            Console.WriteLine("----------------------");
        }
    }
}