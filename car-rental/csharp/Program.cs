using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

class Car
{
    public string Model { get; private set; }
    public string CarType { get; private set; }
    public decimal DailyRate { get; private set; }
    public bool Available { get; internal set; }

    public Car(string model, string carType, decimal dailyRate)
    {
        Model = model;
        CarType = carType;
        DailyRate = dailyRate;
        Available = true;
    }
}

class Customer
{
    public string Name { get; private set; }

    public Customer(string name)
    {
        Name = name;
    }
}

class Rental
{
    public Car Car { get; private set; }
    public Customer Customer { get; private set; }
    public int Days { get; private set; }
    public decimal Total { get { return Car.DailyRate * Days; } }

    public Rental(Car car, Customer customer, int days)
    {
        Car = car;
        Customer = customer;
        Days = days;
    }

    public bool Reserve()
    {
        if (!Car.Available)
            return false;
        Car.Available = false;
        return true;
    }

    public string Summary()
    {
        return string.Format(CultureInfo.InvariantCulture,
            "{0} | {1} ({2}) | {3} day(s) at {4:F2} PLN/day | Total: {5:F2} PLN",
            Customer.Name, Car.Model, Car.CarType, Days, Car.DailyRate, Total);
    }
}

class Program
{
    static void Main()
    {
        Car[] cars = {
            new Car("Toyota Yaris", "Economy", 120m),
            new Car("Skoda Octavia", "Standard", 180m),
            new Car("Toyota RAV4", "SUV", 250m)
        };
        var rentals = new List<Rental>();

        try
        {
            while (true)
            {
                Console.WriteLine("\n1. List cars\n2. Reserve a car\n3. View reservations\n0. Exit");
                switch (ReadInput("Choose an option: "))
                {
                    case "0":
                        return;
                    case "1":
                        for (int index = 0; index < cars.Length; index++)
                        {
                            Car car = cars[index];
                            Console.WriteLine("{0}. {1} ({2}) - {3} PLN/day - {4}",
                                index + 1, car.Model, car.CarType,
                                car.DailyRate.ToString("F2", CultureInfo.InvariantCulture),
                                car.Available ? "Available" : "Reserved");
                        }
                        break;
                    case "2":
                        ReserveCar(cars, rentals);
                        break;
                    case "3":
                        if (rentals.Count == 0)
                            Console.WriteLine("No reservations yet.");
                        foreach (Rental rental in rentals)
                            Console.WriteLine(rental.Summary());
                        break;
                    default:
                        Console.WriteLine("Choose a number from 0 to 3.");
                        break;
                }
            }
        }
        catch (EndOfStreamException)
        {
            // Console input has ended.
        }
    }

    static void ReserveCar(Car[] cars, List<Rental> rentals)
    {
        string name = ReadInput("Customer name: ");
        if (name.Length == 0)
        {
            Console.WriteLine("Enter a customer name.");
            return;
        }

        int number;
        if (!int.TryParse(ReadInput("Car number (see option 1): "), out number)
            || number < 1 || number > cars.Length)
        {
            Console.WriteLine("Invalid car number.");
            return;
        }

        Car car = cars[number - 1];
        if (!car.Available)
        {
            Console.WriteLine("This car is already reserved.");
            return;
        }

        int days;
        if (!int.TryParse(ReadInput("Rental days: "), out days) || days < 1)
        {
            Console.WriteLine("Enter a valid positive whole number of days.");
            return;
        }

        var rental = new Rental(car, new Customer(name), days);
        if (rental.Reserve())
        {
            rentals.Add(rental);
            Console.WriteLine("Reservation confirmed.");
            Console.WriteLine(rental.Summary());
        }
    }

    static string ReadInput(string prompt)
    {
        Console.Write(prompt);
        string input = Console.ReadLine();
        if (input == null)
            throw new EndOfStreamException();
        return input.Trim();
    }
}
