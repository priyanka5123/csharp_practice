using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Animal
    {
        public Animal() { }
        public virtual void Speak()
        {
            Console.WriteLine( "Animallanguage");
        }
    }
    internal class Dog : Animal
    {
        public Dog() { }
        public  override void Speak()
        {
            Console.WriteLine("Woof");
        }
    }
    internal class Cat : Animal
    {
        public Cat() { }
        public override void Speak()
        {
            Console.WriteLine("Meow");

        }
    }
}
