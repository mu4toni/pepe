using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите пэпэ");
                int n = int.Parse(Console.ReadLine());
                int[] pepe = new int[n];
                int[] shnene = new int[n];
                Console.WriteLine("Введите пэпэ чтобы заполнить массив");
                for (int i = 0; i < pepe.Length; i++)
                {
                    pepe[i] = int.Parse(Console.ReadLine());
                }
                Console.WriteLine("Введите шнене чтобы заполнить второй массив");
                for (int i = 0; i < pepe.Length; i++)
                {
                    shnene[i] = int.Parse(Console.ReadLine());
                }
                int[] fa = new int[n];
                for (int i = 0; i < fa.Length; i++)
                {
                    fa[i] = pepe[i] / shnene[i];
                    Console.WriteLine(fa[i]);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ты ввел неправильный пэпэ");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Делить пэпэ нельзя на такой шнене");
            }

        }
    }
}
