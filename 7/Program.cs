using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int n = int.Parse(Console.ReadLine());
                int[] swag = new int[n];
                int[] swag1 = new int[n];
                for(int i = 0; i < swag.Length; i++)
                {
                    swag[i] = int.Parse(Console.ReadLine());
                }
                for (int i = 0; i < swag.Length; i++)
                {
                    swag1[i] = int.Parse(Console.ReadLine());
                }
                int[] swag2 = new int[n];
                for(int i = 0;i < swag2.Length; i++)
                {
                    swag2[i] = swag[i] / swag1[i];
                    Console.WriteLine(swag2[i]);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Неверный формат вводимых данных");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Делить на ноль нельзя");
            }

        }
    }
}
