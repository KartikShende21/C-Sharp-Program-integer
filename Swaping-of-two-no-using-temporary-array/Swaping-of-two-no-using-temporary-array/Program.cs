using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swaping_of_two_no_using_temporary_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[]arr=new int[2];
            Console.WriteLine("Enter your first no");
            arr[0]=Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter your second array");
            arr[1]=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Before swaping : a={arr[0]},b={arr[1]}");

            arr[0] = arr[0] + arr[1];
            arr[1] = arr[0] - arr[1];
            arr[0] = arr[0] - arr[1];

            Console.WriteLine($"After swaping of two no : a={arr[0]},b={arr[1]}");

            

        }
    }
}
