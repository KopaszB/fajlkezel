using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _5.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {

            using (StreamReader olvas = new StreamReader("data.txt"))
            {
                int db = 0;
                while (!olvas.EndOfStream)
                {
                    olvas.ReadLine();
                    db++;
                }
                Console.WriteLine($"A fájlban {db} sor található.");
            }
            Console.ReadLine();
        }
    }
}
