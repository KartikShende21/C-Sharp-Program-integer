using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pascal_Traingle_print
{
    internal class Program
    {
        static int c (int n,int r)
        {
            int rec = 1;
            for(int i=0;i<r;i++)
            {
                rec *= (n - i);
                rec /= (i + 1);
            }
            return rec;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter rows:");
            int n = Convert.ToInt32(Console.ReadLine());
            for(int i=0;i<n;i++)
            {
                for (int j = 0; j <= i; j++)
                    Console.Write(c(i, j) + " ");
                Console.WriteLine();
            }
        }
    }
}
