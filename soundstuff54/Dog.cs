using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace soundstuff54
{
    internal class Dog:Animal
    {
        public Dog(string name, int weight) : base(name, weight)
        {
        }

        public override void SoundAnimal()
        {
            string sound = @"dog.wav";
            SoundPlayer simpleSound = new SoundPlayer(sound);
            for (int i = 0; i < 3; i++)
                simpleSound.PlaySync();
        }
    }
}
