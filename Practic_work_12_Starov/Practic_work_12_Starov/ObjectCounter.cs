using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic_work_12_Starov
{
    internal class ObjectCounter
    {
        private static int counter;

        public int Count { get { return counter; } }
        public ObjectCounter() { counter++; }
        public static void White()
        {
            Console.WriteLine($"Кол-во объектов - {counter}");
        }
    }
}
