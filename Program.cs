using ConsoleApp1;
using System;
class Program
{
    static void Main()
    {

        Console.Write("Enter a number:");
        int num = int.Parse(Console.ReadLine());
        Console.WriteLine();
        Console.Write("Enter second number:");
        int num2 = int.Parse(Console.ReadLine());
        Console.WriteLine();

        if (num > 0)
        {
            Console.WriteLine(num + " is positive");

        }
        else if (num < 0)
        {
            Console.WriteLine(num + " is negative");
        }
        else
        {
            Console.WriteLine(num + " is zero.");
        }
        if (num % 2 == 0)
        {
            Console.WriteLine(num + " is even");
        }
        else
        {
            Console.WriteLine(num + " is odd");
        }
        if (IsPrime(num))
        {
            Console.WriteLine(num + " is prime");
        }
        else
        {
            Console.WriteLine(num + " is not prime");

        }
        Console.WriteLine("Sum of " + num + " and " + num2 + " is " + Add(num, num2));
        Class1 class1 = new Class1();
        class1.SayHello();
        Car car1 = new Car();
        car1.Brand = "Toyota";
        car1.Model = "Corolla";
        car1.Year = 2020;
        car1.Start();
        car1.Stop();

        Car car2 = new Car();
        car2.Brand = "Honda";
        car2.Model = "CRV";
        car2.Year = 2023;
        car2.Start();
        car2.Stop();

        Car car3 = new Car("BMW", "X5", 2022);
        car3.Start();
        car3.Stop();

        List<Employee> employees = new List<Employee>
        {
            new Employee{Id=1, Name="Alice", Salary=12000 },
            new Employee{Id=2, Name="Alex", Salary=16000 },

            new Employee{Id=3, Name="lisa", Salary=19000 }

        };
        Console.WriteLine("Employee Details: \n");
        foreach (Employee employee in employees)
        {
            employee.Display();
        }
        Employee highest = employees[0];
        foreach (Employee employee in employees)
        {
            if (employee.Salary > highest.Salary)
            {
                highest = employee;
            }
        }
        Console.WriteLine("\n ----Highest Salary Employee----");
        highest.Display();

        Console.WriteLine("\n ----Inheritance----");

        Employees emp = new Employees(1, "John", 50000);
        emp.Display();

        Console.WriteLine("\n ----Polymorphism----");
        Animal animal;
        animal = new Dog();
        animal.Speak();
        animal = new Cat();
        animal.Speak();

        Console.WriteLine("\n ----Abstract Class----");
        Shape c = new Circle(5);
        Console.WriteLine("Circle Area: " + c.Area());

        Shape r = new Rectangle(4, 6);
        Console.WriteLine("Rectangle Area: " + r.Area());
    
}
    public static bool IsPrime(int num)
    {
        if (num <= 1)
        {
            return false;
        }
        for (int i = 2; i * i <= num; i++)
        {
            if (num % i == 0) 
            {
                return false;
            }

        }
        return true;
    }
    public static int Add(int x, int y)
    {
        return x + y;
    }
}