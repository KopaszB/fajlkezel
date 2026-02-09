using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _6.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (File.Exists("config.txt"))
            {
                Console.WriteLine("Létezik a fájl.");
            }
            else
            {
                using (StreamWriter iro = new StreamWriter("config.txt"))
                {
                    iro.WriteLine("Adat");
                }
            }
            Console.ReadKey();  
        }
    }
}
