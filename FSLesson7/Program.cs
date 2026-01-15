using FSLesson7.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSLesson7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dog dog = new Dog();
            Cat cat = new Cat();

            Animal[] animals = {dog,cat};

            foreach (var a in animals) 
            {
                if(a == dog)
                {
                    a.Speak("Hav Hav");
                }
                else
                {
                    a.Speak("Miyav Miyav");
                }
            };

        }
    }
}
