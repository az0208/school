using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace soundstuff54
{
    internal class Zoo
    {
        private Animal[] animal;
        private int index;
        public Zoo(int count)
        {
            animal = new Animal[count];
            index = 0;
        }
        public void AddAnimal(Animal a)
        {
            if (index < animal.Length)
{
                animal[index] = a;
                index++;
            }
        }
        public void PrintAnimal()
        {
            for (int i = 0; i < animal.Length; i++)
            {
                Console.WriteLine(animal[i].GetName());
                animal[i].SoundAnimal();
            }
        }
    }
}
