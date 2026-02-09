using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _4.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (StreamWriter iro = new StreamWriter("data.txt",true))
            {
                iro.WriteLine("Szivárvány látható.");
            }
            Console.ReadLine();
        }
    }
}
