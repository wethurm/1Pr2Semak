using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1prSWAG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите число");
                int a = int.Parse(Console.ReadLine());
            }
            catch(FormatException)
            {
                Console.WriteLine("Неверный формат");
            }
        }
    }
}
