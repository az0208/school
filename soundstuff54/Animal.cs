using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace soundstuff54
{
    internal class Animal
    {
        private string name;
        private int weight;
        public Animal(string name, int weight)
        {
            this.name = name;
            this.weight = weight;
        }
        public string GetName()
        {
            return this.name;
        }
        public virtual void SoundAnimal()
        {
        }
    }
}
