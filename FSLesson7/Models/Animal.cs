using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace FSLesson7.Models
{
    abstract class Animal
    {
        public virtual void Speak(string voice)
        {
            Console.WriteLine(voice);
        } 
        

    }
}
