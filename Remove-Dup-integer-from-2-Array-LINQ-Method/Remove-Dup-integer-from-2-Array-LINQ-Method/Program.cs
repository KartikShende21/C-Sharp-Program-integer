using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Remove_Dup_integer_from_2_Array_LINQ_Method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your First array");
            int[]arr1=Console.ReadLine().Split(' ').Select(int.Parse).ToArray();

            Console.WriteLine("Enter your Second array");
            int[] arr2 = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();

            var result=arr1.Concat(arr2).Distinct();

            Console.WriteLine("Unique Element");
            foreach (var item in result)
                Console.WriteLine(item + " ");
        }
    }
}
