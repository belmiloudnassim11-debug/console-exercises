# Assignment 2 – Car rental

Two console apps for the same car rental system. A **Car** stores its type, daily rate and availability. A **Customer** stores the renter's name. A **Rental** connects a car and a customer, records the rental days, and calculates the total as daily rate × days.

## Run from the repository root

- Python 3 — `python car-rental/main.py`
- C# with the .NET 8 SDK — `dotnet run --project car-rental/csharp`

## Example

Choose **1** to list the cars. Choose **2** to reserve one, enter **Alex**, select car **2** (Standard), and enter **3** days. The confirmation shows **540.00 PLN**. Choose **3** to view the reservation or **0** to exit.

Each car can be reserved once per run. Reservations and availability are stored in memory until the program exits.
