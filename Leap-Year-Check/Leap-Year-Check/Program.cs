using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Leap_Year_Check
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter year =");
            int y=Convert.ToInt32(Console.ReadLine());
            if((y%4==0)||(y%100!=0 && y%4==0))
            {
                Console.WriteLine("This is leap year");
            }
            else
            {
                Console.WriteLine("THis not leap year");
            }
        }
    }
}
