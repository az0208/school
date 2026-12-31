using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMMADASF
{
    internal class Painter:Artist
    {
        public Painter(int NumberOfFans): base(NumberOfFans)
        {
            this.NumberOfFans = NumberOfFans;
        }
        public void PainterPrint()
        {
            Console.WriteLine("I am a great painter");
        }
    }
}
