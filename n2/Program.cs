using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace n2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите первый пэпэ: ");
                int a = int.Parse(Console.ReadLine());

                Console.WriteLine("Введите второй шнене: ");
                int b = int.Parse(Console.ReadLine());

                int result = a / b;

                Console.WriteLine(result);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Делить пэпэ на такой шнене нельзя, ватафа это же банально");
            }
            catch (FormatException)
            {
                Console.WriteLine("ты написал неправильные шнене пепе");
            }
        }
    }
}
