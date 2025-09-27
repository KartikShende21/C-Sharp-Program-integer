using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Convert_number_into_Word
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] words = {"Zero","One","Two",  "Three", "Foure", "Five"
                                ,"Six","Seven","Eigth","Nine"};
            Console.WriteLine("Enter your number");
            int n = Convert.ToInt32(Console.ReadLine());

            string Result = " ";
            while(n > 0)
            {
                int d = n % 10;
                Result = words[d] + " " + Result;
                n /= 10;

            }
            Console.WriteLine("Result=" + Result);
        }
    }
}
