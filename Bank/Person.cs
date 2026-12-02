using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classes
{
    internal class Person
    {
        private int age;
        private string name;
        public int Age
        {
            get { return age; }
            set { age = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public void IntroduceYourself()
        {
            Console.WriteLine($"Здравейте ! Аз съм {Name} и съм на {Age} години");
        }
    }
}
