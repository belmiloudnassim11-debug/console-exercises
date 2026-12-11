from dataclasses import dataclass
from decimal import Decimal


@dataclass
class Car:
    model: str
    car_type: str
    daily_rate: Decimal
    available: bool = True


@dataclass
class Customer:
    name: str


@dataclass
class Rental:
    car: Car
    customer: Customer
    days: int

    @property
    def total(self):
        return self.car.daily_rate * self.days

    def reserve(self):
        if not self.car.available:
            return False
        self.car.available = False
        return True

    def summary(self):
        return (
            f"{self.customer.name} | {self.car.model} ({self.car.car_type}) | "
            f"{self.days} day(s) at {self.car.daily_rate:.2f} PLN/day | "
            f"Total: {self.total:.2f} PLN"
        )


def main():
    cars = [
        Car("Toyota Yaris", "Economy", Decimal("120")),
        Car("Skoda Octavia", "Standard", Decimal("180")),
        Car("Toyota RAV4", "SUV", Decimal("250")),
    ]
    rentals = []

    while True:
        print("\n1. List cars\n2. Reserve a car\n3. View reservations\n0. Exit")
        choice = input("Choose an option: ").strip()

        if choice == "0":
            return
        if choice == "1":
            for number, car in enumerate(cars, 1):
                status = "Available" if car.available else "Reserved"
                print(f"{number}. {car.model} ({car.car_type}) - "
                      f"{car.daily_rate:.2f} PLN/day - {status}")
        elif choice == "2":
            name = input("Customer name: ").strip()
            if not name:
                print("Enter a customer name.")
                continue

            try:
                number = int(input("Car number (see option 1): "))
                if not 1 <= number <= len(cars):
                    raise ValueError
            except ValueError:
                print("Invalid car number.")
                continue

            car = cars[number - 1]
            if not car.available:
                print("This car is already reserved.")
                continue

            try:
                days = int(input("Rental days: "))
                if not 1 <= days <= 2147483647:
                    raise ValueError
            except ValueError:
                print("Enter a valid positive whole number of days.")
                continue

            rental = Rental(car, Customer(name), days)
            if rental.reserve():
                rentals.append(rental)
                print("Reservation confirmed.")
                print(rental.summary())
        elif choice == "3":
            if not rentals:
                print("No reservations yet.")
            for rental in rentals:
                print(rental.summary())
        else:
            print("Choose a number from 0 to 3.")


if __name__ == "__main__":
    try:
        main()
    except EOFError:
        pass
