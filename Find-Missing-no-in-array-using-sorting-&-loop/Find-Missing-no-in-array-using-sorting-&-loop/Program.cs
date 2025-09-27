using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_Missing_no_in_array_using_sorting___loop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 4, 6 };
            Array.Sort(arr);
            int missing = -1;
            for (int i=0;i<arr.Length;i++)
            {
                if (arr[i] !=i+1)
                {
                    missing = i + 1;
                    break;
                }
            }
            Console.WriteLine("Missing no in array(sorting and looping):" + missing);
        }
    }
}
