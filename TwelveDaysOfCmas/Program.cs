using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_1_Q3
{
    class Program
    {
        static void Main(string[] args)
        {
            double P, r, I, x; // principal, monthly rate, and installment
            int n; // number of years
            Console.WriteLine("Input principal and monthly rate");
            Console.WriteLine("Input annual rate in %:");
            if (!double.TryParse(Console.ReadLine(), out P) || !double.TryParse(Console.ReadLine(), out r))
            {
                Console.WriteLine("Invalid input.");
                return;
            }
            r = r / 1200;
            Console.WriteLine("Input number of years");
            if (!int.TryParse(Console.ReadLine(), out n))
            {
                Console.WriteLine("Invalid input.");
                return;
            }
            Console.WriteLine("Compute (1+r)^ 12n");
            x = Math.Pow(1 + r, 12 * n);
            Console.WriteLine("pow (1+r, 12*n) AKA x is " + x);
            I = P * x * r / (x - 1);
            Console.WriteLine("installment is " + I);
            Console.WriteLine("Total payment is " + 12 * n * I);
            double installment;
            Console.WriteLine("Input monthly installment");
            if (!double.TryParse(Console.ReadLine(), out installment))
            {
                Console.WriteLine("Invalid input.");
                return;
            }
            double newx = 1.0 / (1 - P * r / installment);
            int months = (int)(Math.Log(newx) / Math.Log(1 + r));
            Console.WriteLine("Remaining number of months is " + months);
        }
    }
}
