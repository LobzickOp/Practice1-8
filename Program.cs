using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практична1_Зд8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Гамай");

            Console.Write("Введіть суму грошей для видачі: ");
            if (!int.TryParse(Console.ReadLine(), out int amount) || amount < 0)
            {
                Console.WriteLine("Помилка: введіть коректне ціле додатне число.");
                return;
            }

            int[] denominations = { 50, 20, 10, 5, 1 };

            Console.WriteLine($"\nРозподіл суми {amount} по купюрах:");


            foreach (int bill in denominations)
            {
                int count = amount / bill;

                amount %= bill;

                if (count > 0)
                {
                    Console.WriteLine($"Номінал {bill}: {count} шт.");
                }
            }
        }
    }
}
