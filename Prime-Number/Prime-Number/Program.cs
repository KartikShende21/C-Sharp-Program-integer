using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prime_Number
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Enter your number");
            //int input =Convert.ToInt32(Console.ReadLine());

            //bool IsPrime = false;

            //if(input<=1)
            //{
            //    IsPrime = false;
            //}
            //else
            //{
            //    for(int i=2;i<input/2;i++)
            //    {
            //        if(input%i==0)
            //        {
            //            IsPrime=true;
            //            break;
            //        }
            //    }
            //}
            //if(IsPrime!=false)
            //{
            //    Console.WriteLine("Is Prime number");
            //}
            //else
            //{
            //    Console.WriteLine("Not Prime Number");
            //}
            //=========================================================//
            Console.WriteLine("Enter your number");
            int input=Convert.ToInt32(Console.ReadLine());

            int flag = 1;
            if(input == 0) flag = 0;
            else
            {
                for(int i=2;i<=input/2;i++)
                {
                    if(input%i == 0)
                    {
                        flag = 0;
                        break;
                    }
                }
            }
            if(flag == 0)
            {
                Console.WriteLine("is prime");
            }
            else
            {
                Console.WriteLine("Not Prime");
            }
        }
    }
}
