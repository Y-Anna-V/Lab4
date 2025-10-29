using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = Convert.ToInt32(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i < 2 * n; i+=2)
            {
                sum += i;
            }
            Console.WriteLine(sum);
        }
    }
}
