using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Virtual___Overriding
{
    internal class Animal
    {
        public virtual void MakeSounds()
        {
            Console.WriteLine("Animal MakeSounds.");
        }
    }
    internal class Cat : Animal
    {
        public override void MakeSounds()
        {
            Console.WriteLine("Cat Says: Meow Meow.");
        }
    }
    internal class Dog : Animal
    {
        public override void MakeSounds()
        {
            Console.WriteLine("Dog Says: Woaf Woaf.");
        }

    }
    internal class Crow : Animal
    {
        public override void MakeSounds()
        {
            Console.WriteLine("Crow Says: Kaw Kaw.");
        }
    }
    internal class Lion : Animal
    {
        public override void MakeSounds()
        {
            Console.WriteLine("Lios Says: agrrrrrrr");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal[] objects = {new Animal(),new Cat(),new Dog(),new Crow(),new Lion()};

            int i = 1;

            do
            {
               
                Console.Write($"{i}:");
                objects[i].MakeSounds();
                i++;

            } while (i < objects.Length);

           
            Console.ReadKey();
        }
    }
}
