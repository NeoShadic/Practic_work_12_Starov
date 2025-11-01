using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Practic_work_12_Starov
{
    internal class Program
    {
        static void Main(string[] args) { task5(); }

        static void task1()
        {
            int one = 5;
            int two = 0;
            int three = 7;

            Console.WriteLine($"Деление - " + Calculator.Divide(three, two));
            Console.WriteLine($"Сложение - " + Calculator.Add(three, one));
            Console.WriteLine($"Вычитание - " + Calculator.Subtract(one, three));
            Console.WriteLine($"Умножение - " + Calculator.Multiply(one, three));
        }
        static void task2()
        {
            ProgramConfig.OnProgram();
        }
        static void task3()
        {
            ObjectCounter one = new ObjectCounter();
            ObjectCounter two = new ObjectCounter();
            ObjectCounter three = new ObjectCounter();
            ObjectCounter four = new ObjectCounter();

            ObjectCounter.White();
        }
        static void task4()
        {
            Book Hi = new Book(123123123, "Hi", "Danya");
            Hi.Info();
        }
        static void task5()
        {
            Settings.Way();
        }
    }
}
