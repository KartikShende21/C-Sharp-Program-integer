using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_squre_Root_Of_Number_Using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your number=");
            double num=Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Squre Root:" + SqureRoot(num));
        }
        static double SqureRoot(double n,double quee=1)
        {
            if(Math.Abs(quee*quee-n)<0.0001)
            {
                return quee;
            }
            return (int)SqureRoot(n, (quee + n / quee) / 2);
        }
    }
}
