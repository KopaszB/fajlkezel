using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _3.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (StreamReader olvas = new StreamReader("data.txt"))
            {
                while (!olvas.EndOfStream)
                {
                    string sor = olvas.ReadLine();
                    Console.WriteLine(sor);
                }
            }
            Console.ReadKey();
        }
    }
}
