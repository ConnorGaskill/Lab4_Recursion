using System.Reflection.Metadata;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Lab4_Recursion.cs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Factorial: 0, 5(optional: behavior for negative)
            //Fibonacci: 0, 1, 7
            //SumArray: empty array, small arrays[1, 2, 3]
            //Contains: present and absent values; first / last positions

            Console.WriteLine($"Factorial 0: {Factorial(0)}");

            Console.WriteLine($"Factorial 5: {Factorial(5)}");

            try
            {
                _ = Factorial(-1);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Factorial -1 throws: {ex.ToString()}");
            }

            Console.WriteLine($"Fibonacci 0: {Fibonacci(0)}");

            Console.WriteLine($"Fibonacci 1: {Fibonacci(1)}");

            Console.WriteLine($"Fibonacci 7: {Fibonacci(7)}");

            try
            {
                _ = Fibonacci(-1);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fibonacci -1 throws: {ex.ToString()}");
            }

            int[] arr1 = { 1 };

            int[] arr2 = { 1, 2 };

            int[] arr3 = { 1, 2, 3 };

            int[] nullArr = null;

            Console.WriteLine($"SumArray [1]: {SumArray(arr1, 0)}");

            Console.WriteLine($"SumArray [1, 2]: {SumArray(arr2, 0)}");

            Console.WriteLine($"SumArray [1, 2, 3]: {SumArray(arr3, 0)}");

            try
            {
                _ = SumArray(nullArr, 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Summing empty array throws: {ex.ToString()}");
            }

            Console.WriteLine($"Checking for value 1 in array[1, 2, 3]... Found? {Contains(arr3, 0, 1)}");

            Console.WriteLine($"Checking for value 3 in array[1, 2, 3]... Found? {Contains(arr3, 0, 3)}");

            Console.WriteLine($"Checking for value 99 in array[1, 2, 3]... Found? {Contains(arr3, 0, 99)}");

            try
            {
                _ = Contains(nullArr, 0, 99);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Checking for value in a null array throws: {ex.ToString()}");
            }
        }

        /// <summary>
        /// Computes the factorial of a non-negative integer n.
        /// </summary>
        /// <param name="n">A non-negative integer.</param>
        /// <returns>The factorial of n.</returns>
        /// <exception cref="ArgumentException">Thrown if n is negative.</exception>
        /// <remarks>Time complexity: O(n), Space complexity: O(n) due to recursive call stack.</remarks>
        public static int Factorial(int n)
        {
            if (n < 0) 
                throw new ArgumentException("Input must be a non-negative integer.");

            if (n == 0) 
                return 1;

            return n * Factorial(n - 1);
        }

        /// <summary>
        /// Computes the nth Fibonacci number using naive recursion.
        /// </summary>
        /// <param name="n">The index (n ≥ 0).</param>
        /// <returns>The nth Fibonacci number.</returns>
        /// <exception cref="ArgumentException">Thrown if n is negative.</exception>
        /// <remarks>Time complexity: O(2^n), Space complexity: O(n) due to recursive call depth.</remarks>
        public static int Fibonacci(int n)
        {
            if (n < 0) 
                throw new ArgumentException("Input must be a non-negative integer.");

            if (n == 0) 
                return 0;

            if (n == 1) 
                return 1;

            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }

        /// <summary>
        /// Recursively computes the sum of all elements in the array starting from the given index.
        /// </summary>
        /// <param name="arr">The array of integers.</param>
        /// <param name="index">The starting index for summation.</param>
        /// <returns>The sum of elements from index to the end of the array.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the array is null.</exception>
        /// <remarks>Time complexity: O(n), Space complexity: O(n) due to recursion stack.</remarks>
        public static int SumArray(int[] arr, int index)
        {
            if (arr == null) 
                throw new ArgumentNullException(nameof(arr), "Input array cannot be null.");

            if (index == arr.Length)
                return 0;

            return arr[index] + SumArray(arr, index + 1);
        }

        /// <summary>
        /// Recursively checks whether the target value exists in the array starting from the given index.
        /// </summary>
        /// <param name="arr">The array to search.</param>
        /// <param name="index">The current index to check.</param>
        /// <param name="target">The value to search for.</param>
        /// <returns>True if the target is found, otherwise false.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the array is null.</exception>
        /// <remarks>Time complexity: O(n), Space complexity: O(n) due to recursion stack.</remarks>
        public static bool Contains(int[] arr, int index, int target)
        {
            if (arr == null) 
                throw new ArgumentNullException("Input array cannot be null.");

            if (index == arr.Length) 
                return false;

            if (arr[index] == target) 
                return true;

            return Contains(arr, index + 1, target);
        }
    }
}
