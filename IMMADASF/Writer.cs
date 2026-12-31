using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMMADASF
{
    internal class Writer:Artist
    {
        public Writer(int NumberOfFans) :base(NumberOfFans)
        {
            this.NumberOfFans = NumberOfFans;
        }
        public void WriterPrint()
        {
            Console.WriteLine("I am a great writer");
        }
    }
}
