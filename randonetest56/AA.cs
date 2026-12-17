using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace randonetest56
{
    internal class AA
    {
        private int num;
        public AA(int num)
        { this.num = num; }
        public void SetNum(int num)
        { this.num = num; }
        public virtual void Foo()
        { Console.WriteLine("inside A "); }
        public void Moo()
        { Console.WriteLine("hello"); }
        public override string ToString()
        {
            return this.num.ToString();
        }
    }
}
