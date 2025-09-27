using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace serch_in_array_using_binary_serch_use_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            Console.WriteLine("Enter your number");
            int key=Convert.ToInt32(Console.ReadLine());
            int pos = BinarySerach(arr, 0, arr.Length - 1, key);
            Console.WriteLine(pos == -1 ? "Not Found" : "found at index =" + pos);
        }
        static int BinarySerach(int[]arr,int left,int rigth,int key)
        {
            if (left > rigth) return -1;
            int mid=(left+rigth)/2;
            if (arr[mid]==key)return mid;
            if (arr[mid]>key)return BinarySerach(arr,left,rigth,key);
            return BinarySerach(arr,mid+1,rigth,key);
        }
    }
}
