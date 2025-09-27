using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace Remove_Dup_int_from_two_array_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your first array:");
            int[] arr1 = ReadArray();

            Console.WriteLine("Enter your Second Array:");
            int[] arr2 = ReadArray();

            //Combined Array
            int[]combined=new int[arr1.Length+arr2.Length];
            int k = 0;
            for(int i=0;i<arr1.Length; i++)
                combined[k++] = arr1[i];
            for(int i=0;i< arr2.Length; i++)
                combined[k++] = arr2[i];

            //Remove duplicate
            int[]result=new int[combined.Length];
            int finalsize = RemoveDuplicateRecursion(combined, result, 0, 0);

            //Print result

            Console.WriteLine("unique value");
            for (int i = 0; i < finalsize; i++)
                Console.Write(result[i] + " ");

        }
        //Read Array from user until end

        static int[] ReadArray()
        {
            string[] input = Console.ReadLine().Split(' ');
            int[] arr = new int[input.Length];
            for (int i = 0; i < input.Length; i++)
                arr[i] = int.Parse(input[i]);
            return arr;
        }

        //Recursion method
        static int RemoveDuplicateRecursion(int[] input, int[]output,int index,int outsize)
        {
            if (index == input.Length)
                return outsize;
            bool IsDuplicate=false;

            //Check inside output
            for(int j=0;j<outsize;j++)
            {
                if (input[index] == output[j])
                {
                    IsDuplicate = true;
                    break;
                }
            }
            if(!IsDuplicate)
            {
                output[outsize] = input[index];
                outsize++;
            }
            return RemoveDuplicateRecursion(input,output,index+1,outsize);
        }

    }
}
