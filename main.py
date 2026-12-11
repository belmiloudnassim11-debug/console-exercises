import math


def read_number(prompt):
    while True:
        try:
            number = float(input(prompt))
            if math.isfinite(number):
                return number
        except ValueError:
            pass
        print("Enter a valid number.")


def read_positive_integer(prompt):
    while True:
        try:
            number = int(input(prompt))
            if number > 0:
                return number
        except ValueError:
            pass
        print("Enter a positive whole number.")


def calculator():
    first = read_number("First number: ")
    second = read_number("Second number: ")
    operation = input("Operation (+, -, *, /): ").strip()

    if operation == "+":
        result = first + second
    elif operation == "-":
        result = first - second
    elif operation == "*":
        result = first * second
    elif operation == "/":
        if second == 0:
            print("Cannot divide by zero.")
            return
        result = first / second
    else:
        print("Invalid operation.")
        return

    print(f"Result: {result:.12g}")


def convert_temperature():
    direction = input("Direction (C or F): ").strip().upper()
    if direction == "C":
        celsius = read_number("Temperature in Celsius: ")
        fahrenheit = celsius * 1.8 + 32
        print(f"{celsius:.12g}°C = {fahrenheit:.12g}°F")
    elif direction == "F":
        fahrenheit = read_number("Temperature in Fahrenheit: ")
        celsius = (fahrenheit - 32) / 1.8
        print(f"{fahrenheit:.12g}°F = {celsius:.12g}°C")
    else:
        print("Enter C or F.")


def student_average():
    count = read_positive_integer("How many grades? ")
    total = 0

    for index in range(1, count + 1):
        while True:
            grade = read_number(f"Grade {index}: ")
            if 1 <= grade <= 6:
                total += grade
                break
            print("Enter a grade from 1 to 6.")

    average = total / count
    print(f"Average: {average:.2f}")
    if average >= 3:
        print("The student passed.")
    else:
        print("The student did not pass.")


def main():
    while True:
        print("\n1. Calculator\n2. Temperature converter\n3. Student average\n0. Exit")
        choice = input("Choose a task: ").strip()
        if choice == "1":
            calculator()
        elif choice == "2":
            convert_temperature()
        elif choice == "3":
            student_average()
        elif choice == "0":
            return
        else:
            print("Choose a number from 0 to 3.")


if __name__ == "__main__":
    try:
        main()
    except EOFError:
        pass
