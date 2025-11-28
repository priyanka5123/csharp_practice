using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Class1
    {
        public void SayHello()
        {
            Console.WriteLine("Hello from Class1!");
            for (int i = 0; i <= 20; i++)
            {
                Console.WriteLine(i);
            }
            int kc = 1;
            while (kc <= 50)
            {
                if (kc % 2 == 0)
                {
                    Console.WriteLine(kc);
                }
                kc++;
            }
            int num;
            do
            {
                Console.Write("Enter -ve num to end loop: ");
                num = int.Parse(Console.ReadLine());
            } while (num >= 0);
            Console.WriteLine("you entered -ve no loop ended");

            string[] fruits = { "Apple", "Banana", "Cherry", "Berry", "Plum" };
            foreach (string s in fruits) { Console.WriteLine(s); }

            int[] ints = { 1, 2, 3, 4, 5, 6, 7 ,8, 9 ,10 };
            int sums = 0;
            int max = ints[0];
            int min = ints[0];
            for (int i = 0; i < ints.Length; i++)
            {
                sums += ints[i];
                if (ints[i] > max)
                {
                    max = ints[i];
                }
                if (ints[i] < min)
                {
                    min = ints[i];
                }
                Console.WriteLine(ints[i]);
            }
            Console.WriteLine(max);
            Console.WriteLine(min);
            List<string> names = new List<string>();
            names.Add("Ajay");
            names.Add("Dev");
            names.Add("Ram");
            names.Add("Raj");
            names.Add("Ganesh");
            names.Add("James");
            names.Add("Aarav");
            names.Remove("Dev");
            Console.WriteLine("--Names--");
            foreach (string s in names)
            {
                Console.WriteLine(s);
            }
        }
       
    }
}
