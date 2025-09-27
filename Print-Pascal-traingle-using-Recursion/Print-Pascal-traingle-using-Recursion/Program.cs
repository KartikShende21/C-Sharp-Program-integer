using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Print_Pascal_traingle_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Rows");
            int n =Convert.ToInt32(Console.ReadLine());
            Pascal(n);
        }
        static int c(int n,int r)
        {
            if (r == 0 || r == n) return 1;
            return c(n - 1, r - 1) + c(n - 1, r);
        }
        static void Pascal(int n,int i=0)
        {
            if (i > n) return;
            for(int j = 1; j <= i;j++)
            {
                Console.Write(c(i, j) + " ");
           
            }
            Console.WriteLine();
            Pascal(n, i + 1);
        }
    }
}
