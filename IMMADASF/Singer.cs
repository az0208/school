using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMMADASF
{
    internal class Singer:Artist
    {
        public Singer(int NumberOfFans): base(NumberOfFans)
        {
            this.NumberOfFans = NumberOfFans;
        }
        public void SingerPrint()
        {
            Console.WriteLine("I am a great singer");
        }
    }
}
