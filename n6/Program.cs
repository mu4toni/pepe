using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введи 5 пэпэ чтобы заполнить массив");
            int[] pepe = new int[5];
            int i = 0;

            while (i < 5)
            {
                try
                {
                    pepe[i] = int.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ты ввел неправильный пэпэ");
                    Console.WriteLine("Постарайся еще раз, я в тебя верю шнене");
                    i--;
                }
                i++;
            }
        }
    }
}
