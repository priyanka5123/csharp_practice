using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Employee
    {
        public Employee() { }
        public Employee(int id, string name, double salary) {
            Id = id;
            Name = name;
            Salary = salary;
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public double Salary { get; set; }

        public void Display()
        {
            Console.WriteLine($"{Name}'s salary is {Salary} and id is {Id}.");
        }
    }
}
