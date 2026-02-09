using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _2.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
               
                using (StreamReader olvas = new StreamReader("hello.txt"))
                {
                    string sor = olvas.ReadLine();
                    Console.WriteLine(sor);
                }
                
            }
            catch (FileNotFoundException ex) 
            {
                Console.WriteLine("Hiba! "+ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba! " + ex.Message);
            }
        
            Console.ReadKey();
        }
    }
}
