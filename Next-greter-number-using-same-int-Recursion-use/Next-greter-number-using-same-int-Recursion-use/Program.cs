using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Next_greter_number_using_same_int_Recursion_use
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number");
            string num=Console.ReadLine();
            Nextpermution(num.ToCharArray());
        }
        static void swap(char[]arr,int i, int j)
        {
            char temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }
        static void Nextpermution(char[]arr)
        {
            int n = arr.Length, i = n - 2;
            while (i >= 0 && arr[i] >= arr[i + 1])
                i--;
            if(i<0)
            {
                Console.WriteLine("Not possible");
                return;
            }
            int j = n - 1;
            while (arr[j] <= arr[i])
                j--;
            swap(arr, i, j);
            Array.Reverse(arr, i + 1, n - i - 1);
            Console.WriteLine(new string(arr));
        }
    }
}
