using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace randonetest56
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AA[] ar = new AA[3];
            ar[0] = new AA(9);
            BB b1 = new BB(14);
            ar[1] = b1;
            CC c1 = new CC(10);
            c1.Foo(b1);
            ar[2] = c1.GetMyBay();
            Console.WriteLine(c1);
            b1.Moo();
            b1.SetNum(100);
            for (int k = 0; k < ar.Length; k++)
            {
                Console.WriteLine(ar[k] + "\n---\n");
            }
            Console.WriteLine(ar);
            Console.WriteLine(b1);
        }
    }
}
