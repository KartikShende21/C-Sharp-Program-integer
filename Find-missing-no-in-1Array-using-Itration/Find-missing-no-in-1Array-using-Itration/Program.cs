using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Find_missing_no_in_1Array_using_Itration
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter your first array");
            string[] Input1 = Console.ReadLine().Split(' ');
            int[] arr1 = Array.ConvertAll(Input1, int.Parse);

            Console.WriteLine("Enter your second array");
            string[] input2 = Console.ReadLine().Split(' ');
            int[] arr2 = Array.ConvertAll(input2, int.Parse);

            Array.Sort(arr1);
            Array.Sort(arr2);

            Console.WriteLine("First array");
            PrintArray(arr1);

            Console.WriteLine("Second array");
            PrintArray(arr2);

            Console.WriteLine("Missing number is:");
            FindMissing(arr1, arr2);
        }

        static void PrintArray(int[] arr)
        {
            foreach (var num in arr)
                Console.Write(num + " ");
            Console.WriteLine();
        }

        static void FindMissing(int[] arr1, int[] arr2)
        {
            // Check for missing numbers in the series of arr1
            int min = arr1[0];
            int max = arr1[arr1.Length - 1];

            for (int num = min; num <= max; num++)
            {
                if (Array.IndexOf(arr1, num) == -1)
                {
                    Console.WriteLine(num + " ");
                }
            }
        }

        //===================================================================//
        //COMPAIRE SECOND ARRAY ONLY MEANS IF SOME INTEGER ARE PRESENT IN  SECOND BUT NOT 
        //PRESENT IN FIRST THEN THIS CODE SHOW WHICH NO IS MISSING IN FIRST ARRAY BUT PRESENT IN SECOND ARRAY

        //*************************************************************************************************//


        //    Console.WriteLine("Enter your first array");
        //    string[] input1 = Console.ReadLine().Split(' ');
        //    int[] arr1 = Array.ConvertAll(input1, int.Parse);

        //    Console.WriteLine("Enter your second array");
        //    string[] input2 = Console.ReadLine().Split(' ');
        //    int[] arr2 = Array.ConvertAll(input2, int.Parse);

        //    Array.Sort(arr1);
        //    Array.Sort(arr2);

        //    Console.WriteLine("First array:");
        //    PrintArray(arr1);

        //    Console.WriteLine("\nSecond array:");
        //    PrintArray(arr2);

        //    // Decide which array is longer → missing must be in the shorter one
        //    if (arr1.Length > arr2.Length)
        //    {
        //        Console.WriteLine($"\nMissing no is {string.Join(" ", FindMissing(arr1, arr2))} in array2");
        //    }
        //    else if (arr2.Length > arr1.Length)
        //    {
        //        Console.WriteLine($"\nMissing no is {string.Join(" ", FindMissing(arr2, arr1))} in array1");
        //    }
        //    else
        //    {
        //        Console.WriteLine("\nNo numbers are missing.");
        //    }
        //}

        //static void PrintArray(int[] arr)
        //{
        //    foreach (var num in arr)
        //        Console.Write(num + " ");
        //    Console.WriteLine();
        //}

        //static int[] FindMissing(int[] source, int[] compare)
        //{
        //    var missing = new System.Collections.Generic.List<int>();
        //    int i = 0, j = 0;
        //    while (i < source.Length && j < compare.Length)
        //    {
        //        if (source[i] == compare[j])
        //        {
        //            i++;
        //            j++;
        //        }
        //        else if (source[i] < compare[j])
        //        {
        //            missing.Add(source[i]);
        //            i++;
        //        }
        //        else
        //        {
        //            j++;
        //        }
        //    }

        //    while (i < source.Length)
        //    {
        //        missing.Add(source[i]);
        //        i++;
        //    }

        //    return missing.ToArray();
        //}
    }
}