using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pepe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите число:");
                int a = int.Parse(Console.ReadLine());
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Нужно говорить не ватаФО, а ватаФАА. понятно? не шнейне, а ШНЕНЕ. пепе, надеюсь тебе понятно, шнене пепе");
            }
        }
    }
}
