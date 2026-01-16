using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите пэпэ");
                int n = int.Parse(Console.ReadLine());
                int[] swag = new int[n];
                int sum = 0;

                for (int i = 0; i < n; i++)
                {
                    swag[i] = int.Parse(Console.ReadLine());
                    sum += swag[i];
                }
                Console.WriteLine(sum);
            }
            catch (FormatException)
            {
                Console.WriteLine("Ты ввел неправильный пэпэ");
            }
        }
    }
}
