using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace soundstuff54
{
    internal class Cow:Animal
    {
        public Cow(string name, int weight) : base(name, weight)
        {
        }
        public override void SoundAnimal()
        {
            string sound = @"cow.wav";
            SoundPlayer simpleSound = new SoundPlayer(sound);
            simpleSound.PlaySync();
        }
    }
}
