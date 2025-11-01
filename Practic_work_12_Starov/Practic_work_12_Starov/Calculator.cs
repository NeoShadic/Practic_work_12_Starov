using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic_work_12_Starov
{
    internal class Calculator
    {
        public static int Add(int a, int b) { return a + b; }
        public static int Subtract(int a, int b) { return a - b; }
        public static int Multiply(int a, int b) {return a * b; }
        public static int Divide(int a, int b)
        {
            if(b != 0)
            {
                return a / b;
            }
            Console.WriteLine("На ноль делить нельзя.");
            return 0;
        }
    }
}
