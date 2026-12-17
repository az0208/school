using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace randonetest56
{
    internal class CC
    {
        private int num;
        private BB myBay;
        public CC(int num)
        {
            this.num = 0;
            this.myBay = new BB(num);
        }
        public void SetNum(int num)
        { this.num = num; }
        public void Foo(AA obj)
        { obj.Foo(); }
        public BB GetMyBay()
        { return this.myBay; }
        public override string ToString()
        {
            return "" + this.num.ToString() + " " + this.myBay.ToString();
        }
    }
}
