using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serech_in_array_using_binary_serche
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            Console.WriteLine("Enter number to serch=");
            int key=Convert.ToInt32(Console.ReadLine());
            int left = 0, right = arr.Length - 1, pos = -1;
            while(left<=right)
            {
                int mid=(left+right)/2;
                if (arr[mid]==key)
                {
                    pos = mid;
                    break;
                }
                if (arr[mid]>key)
                {
                    right = mid - 1;
                }
                else
                {
                    left = mid + 1;
                }
            }
            Console.WriteLine(pos == -1 ? "Not fount" : "found at array" + pos);
        }
    }
}
