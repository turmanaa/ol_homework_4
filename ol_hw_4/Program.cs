
class Student
{
    public string Name;
    public int Age;
    public void ShowInfo() => Console.WriteLine($"Name: {Name}, Age: {Age}");
}

class Car
{
    public string Brand;
    public int Year;
    public Car(string brand, int year) { Brand = brand; Year = year; }
}

struct Rectangle
{
    public double Width;
    public double Height;
    public double GetArea() => Width * Height;
}

enum OrderStatus { Pending, Approved, Rejected }

class Calculator
{
    public static int Add(int a, int b) => a + b;
    public static int Multiply(int a, int b) => a * b;
}

namespace School
{
    class Teacher
    {
        public string Name;
        public string Subject;
    }
}



