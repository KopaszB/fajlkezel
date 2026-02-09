using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _1.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (StreamWriter iro = new StreamWriter("hello.txt"))
            {
                iro.WriteLine("Hello, Világ!");
            }
            Console.WriteLine("Fájlbaírás megtörtént!");
            Console.ReadKey();
        }
    }
}
