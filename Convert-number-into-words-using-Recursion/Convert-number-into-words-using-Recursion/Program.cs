using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Convert_number_into_words_using_Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter number");
            int num=Convert.ToInt32(Console.ReadLine());

            ToWords(num);
        }
        static string[] words = {"Zero", "One", "Two", "THree", "Four", "Five", "Six", "Seven",
                                    "Eigth","Nine",};
        static void ToWords(int num)
        {
            if (num == 0) return;
            ToWords(num / 10);
            Console.WriteLine(words[num % 10] + " ");
        }
    }
}
