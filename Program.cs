using System;
using System.Collections.Generic;
using System.Linq;

namespace Assignments4._3
{
    internal class Program
    {
            static void Main(string[] args)
        {
            Problem1();
            Problem2();
            Problem3();

            Console.WriteLine("All problems solved. Press any key to exit.");
            Console.ReadKey();
        }

            static void Problem1()
            {
                Console.WriteLine("=== Problem 1: Electricity Bill Calculation ===");
                Console.Write("Enter Customer ID: ");
                string customerId = Console.ReadLine();

                Console.Write("Enter Customer Name: ");
                string customerName = Console.ReadLine();

                Console.Write("Enter Units Consumed: ");
                int units = int.Parse(Console.ReadLine());

                decimal rate;
                if (units < 200)
                    rate = 1.20m;
                else if (units < 400)
                    rate = 1.50m;
                else if (units < 600)
                    rate = 1.80m;
                else
                    rate = 2.00m;

                decimal baseAmount = units * rate;
                decimal surcharge = baseAmount > 400 ? baseAmount * 0.15m : 0m;
                decimal netAmount = baseAmount + surcharge;

                Console.WriteLine($"\nCustomer IDNO : {customerId}");
                Console.WriteLine($"Customer Name : {customerName}");
                Console.WriteLine($"Unit Consumed : {units}");
                Console.WriteLine($"Amount Charges @${rate:F2} per unit : {baseAmount:F2}");
                Console.WriteLine($"Surcharge Amount : {surcharge:F2}");
                Console.WriteLine($"Net Amount Paid By the Customer : {netAmount:F2}");
                Console.WriteLine("==============================================\n");
            }

            static void Problem2()
            {
                Console.WriteLine("=== Problem 2: Frequency of Elements in Array ===");
                Console.Write("Input the number of elements to be stored in the array: ");
                int n = int.Parse(Console.ReadLine());
                int[] arr = new int[n];

                for (int i = 0; i < n; i++)
                {
                    Console.Write($"element - {i} : ");
                    arr[i] = int.Parse(Console.ReadLine());
                }

                Dictionary<int, int> freq = new Dictionary<int, int>();
                foreach (int val in arr)
                {
                    if (freq.ContainsKey(val))
                        freq[val]++;
                    else
                        freq[val] = 1;
                }

                Console.WriteLine("\nFrequency of all elements of array:");
                foreach (var kvp in freq)
                    Console.WriteLine($"{kvp.Key} occurs {kvp.Value} times");
                Console.WriteLine("==============================================\n");
            }

            static void Problem3()
            {
                Console.WriteLine("=== Problem 3: Unique Elements in Array ===");
                Console.Write("Input the number of elements to be stored in the array: ");
                int m = int.Parse(Console.ReadLine());
                int[] arr2 = new int[m];

                for (int i = 0; i < m; i++)
                {
                    Console.Write($"element - {i} : ");
                    arr2[i] = int.Parse(Console.ReadLine());
                }

                Console.WriteLine("\nThe unique elements found in the array are:");
                foreach (int val in arr2)
                {
                    if (arr2.Count(x => x == val) == 1)
                        Console.Write(val + " ");
                }
                Console.WriteLine("\n==============================================\n");
            }
        }
}
