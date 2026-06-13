using School;

Student i = new Student { Name = "Nika", Age = 19 };
i.ShowInfo();

Car car = new Car("audi", 2025);
Console.WriteLine($"Brand: {car.Brand}, Year: {car.Year}");

Rectangle rec = new Rectangle {Width = 6, Height = 7};
Console.WriteLine($"Area: {rec.GetArea()}");

OrderStatus status = OrderStatus.Approved;
Console.WriteLine($"Status: {status}");


Console.WriteLine($"add: {Calculator.Add(6, 7)}");
Console.WriteLine($"multiply: {Calculator.Multiply(6, 7)}");

Teacher teacher = new Teacher { Name = "asmat", Subject = "Math" };
Console.WriteLine($"Teacher: {teacher.Name}, Subject: {teacher.Subject}");
