using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic_work_12_Starov
{
    internal class Settings
    {
        private static readonly string configPath;
        static Settings()
        {
            configPath = "E:Project VS/Practic_work_12_Starov/Practic_work_12_Starov/App.config";
        }
        public static void Way()
        {
            Console.WriteLine(configPath);
        }
    }
}