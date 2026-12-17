using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace soundstuff54
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int countA = 3;
            Zoo zoo = new Zoo(countA);
            Cat cat1 = new Cat("siami", 5);
            zoo.AddAnimal(cat1);
            zoo.AddAnimal(new Dog("duberman", 10));
            zoo.AddAnimal(new Cow("chocolate", 200));
            zoo.PrintAnimal();
        }
    }
}
