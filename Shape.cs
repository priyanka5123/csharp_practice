using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    abstract class Shape
    {
        public abstract double Area();
        
    }
    internal  class Circle : Shape
    {
        protected Circle() { }
        public double Radius {  get; set; }
        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double Area()
        {
            return Math.PI*Radius*Radius;
        }
    }
    internal  class Rectangle : Shape
    {
        protected Rectangle() { }
        public double Length {  get; set; }
        public double Width { get; set; }
        public Rectangle(double width, double length)
        {
            Width = width;
            Length = length;

        }
        public override double Area()
        {
            return Length*Width;

        }
    }
}
