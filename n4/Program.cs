using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите пэпэ");
                int[] shnene = { 1, 2, 3, 4, 5 };
                int i = int.Parse(Console.ReadLine());
                Console.WriteLine(shnene[i]);
            }
            catch (FormatException)
            {
                Console.WriteLine("Ты ввел неправильный пэпэ");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Шнене находится за границами пэпэ");
            }
        }
    }
}
