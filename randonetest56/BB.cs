using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace randonetest56
{
    internal class BB:AA
    {
        private int num;
        public BB(int num) : base(num)
        {
            this.num = num + 1;
        }
        public override void Foo()
        {
            Console.WriteLine("inside B ");
        }
        public override string ToString()
        {
            return base.ToString() + " " + this.num.ToString();
        }
    }
}
