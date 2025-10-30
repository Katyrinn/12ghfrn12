using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _222222222222222
{
    internal class Config
    {



        public const string Version = "1.1.2";
        public const string Developer = "Крутой перец";

        public static void PrintProgramInfo()
        {
            Console.WriteLine($"Версия : {Version}");
            Console.WriteLine($"Разработчик: {Developer}");
        }
    }

}
