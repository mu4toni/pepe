using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите пэпэ ");
                int n = int.Parse(Console.ReadLine());
                int[] pepe = new int[n];
                Console.WriteLine("из чего он будет шнене состоять фа");
                for (int i = 0; i < n; i++)
                {
                    pepe[i] = int.Parse(Console.ReadLine());
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ты ввел неправильный пэпэ");
            }
        }
    }
}
