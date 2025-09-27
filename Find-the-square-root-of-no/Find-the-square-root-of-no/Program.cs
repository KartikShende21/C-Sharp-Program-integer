using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_the_square_root_of_no
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number:");
            double n= Convert.ToInt32(Console.ReadLine());
            double quess = n / 2, prev = 0;
            while (Math.Abs(quess - prev) > 0.0001)
            {
                prev = quess;
                quess = (quess + n / quess) / 2;
            }
            Console.WriteLine("Square root=" + (int)quess);
        }
    }
}
