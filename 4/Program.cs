using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int[] swag = {1, 2, 3, 4, 5};
                int i = int.Parse(Console.ReadLine());
                Console.WriteLine(swag[i]);
            }
            catch (FormatException)
            {
                Console.WriteLine("Неверный формат вводимых данных");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Индекс за границами массива");
            }
        }
    }
}
