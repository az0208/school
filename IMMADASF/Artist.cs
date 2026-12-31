using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMMADASF
{
    internal class Artist
    {
        protected int NumberOfFans;

        public Artist(int NumberOfFans)
        {
            this.NumberOfFans = NumberOfFans;
        }

        public void ArtistPrint()
        {
            Console.WriteLine("I have a very soul because I am an Artist, I have", NumberOfFans, "fans that admire me");
        }
    }
}
