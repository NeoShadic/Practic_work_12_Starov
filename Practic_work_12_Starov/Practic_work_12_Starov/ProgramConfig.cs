using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Practic_work_12_Starov
{
    internal class ProgramConfig
    {
        private const string version = "1.0";
        private const string owner = "Criterion Games";

        public static void OnProgram()
        {
            Console.WriteLine($"Версия программы - {version}, Разработчик - {owner}");
        }
    }
}
