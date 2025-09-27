using System;

namespace Remove_Dup_int_from_two_array_using_Itration
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr1 = new int[2];
            int[] arr2 = new int[2];
            int size1 = 0, size2 = 0;

            Console.WriteLine("Enter your First Array (end with -1):");
            while (true)
            {
                int num = int.Parse(Console.ReadLine());
                if (num == -1) break;
                if (size1 == arr1.Length)
                    Array.Resize(ref arr1, arr1.Length * 2);
                arr1[size1++] = num;
            }

            Console.WriteLine("Enter your Second Array (end with -1):");
            while (true)
            {
                int num = int.Parse(Console.ReadLine());
                if (num == -1) break;
                if (size2 == arr2.Length)
                    Array.Resize(ref arr2, arr2.Length * 2);
                arr2[size2++] = num;
            }

            Console.WriteLine("Size Of First Array:" + size1);
            Console.WriteLine("Size Of Second Array:" + size2);

            // Combine both arrays
            int[] combined = new int[size1 + size2];
            int combinedsize = 0;

            for (int i = 0; i < size1; i++)
                combined[combinedsize++] = arr1[i];

            for (int i = 0; i < size2; i++)
                combined[combinedsize++] = arr2[i];

            // Remove duplicates
            int finalsize = 0;
            int[] finalarr = new int[combinedsize];

            for (int i = 0; i < combinedsize; i++)
            {
                bool IsDuplicate = false;
                for (int j = 0; j < finalsize; j++)
                {
                    if (finalarr[j] == combined[i])   // ✅ compare elements
                    {
                        IsDuplicate = true;
                        break;
                    }
                }
                if (!IsDuplicate)
                {
                    finalarr[finalsize++] = combined[i];
                }
            }

            // Sort (simple bubble sort)
            for (int i = 0; i < finalsize - 1; i++)
            {
                for (int j = i + 1; j < finalsize; j++)
                {
                    if (finalarr[i] > finalarr[j])   // ✅ fixed
                    {
                        int temp = finalarr[i];
                        finalarr[i] = finalarr[j];
                        finalarr[j] = temp;          // ✅ corrected swap
                    }
                }
            }

            // Print final array
            Console.WriteLine("Final Array (Unique + Sorted):");
            for (int i = 0; i < finalsize; i++)
                Console.Write(finalarr[i] + " ");
        }
    }
}
