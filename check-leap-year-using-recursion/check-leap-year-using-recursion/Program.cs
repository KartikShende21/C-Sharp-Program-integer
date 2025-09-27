using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace check_leap_year_using_recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your year");
            int y = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(IsLeep(y) ? "this is leap year" : "this not leap year");
        }
        static bool IsLeep(int y)
        {
            if(y%400==0)
                return true;
            if(y%100==0)
                return false;
            return y % 4 == 0;
        }
    }
}
