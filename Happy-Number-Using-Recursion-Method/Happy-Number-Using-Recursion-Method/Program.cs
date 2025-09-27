using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Happy_Number_Using_Recursion_Method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your happy number");
            int num=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(IsHappy(num) ? "Happay number" : "not happay number");
        }
        static int SumSqueres(int n)
        {
            if(n==0) return 0;
            int d = n % 10;
            return d * d + SumSqueres(n / 10);
        }
        static bool IsHappy(int n)
        {
            if(n==1)return true;
            if(n==4)return false;
            return IsHappy(SumSqueres(n));
        }
       
    }
}
