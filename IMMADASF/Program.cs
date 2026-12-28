using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMMADASF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Singer singer = new Singer(4);
            singer.SingerPrint();
            singer.PainterPrint();
            singer.ArtistPrint();
            Artist artist1 = new Artist(200);
            artist1.ArtistPrint();
            artist1.SingerPrint();
            ((Singer)artist1).SingerPrint();
            Singer s = ((Singer)artist1);

            Artist artist2 = new Singer(5);
            artist2.ArtistPrint();
            artist2.SingerPrint();

        }
    }
}
