using System;

namespace UprProgArrays_17._04._2026
{/*
  1. Даден е масив А, съдържащ n на брой (3 < n < 20) произволни числа. 
    Напишете програма, която определя дали в масива се съдържат два последователни 
    равни елемента.
  2. .....
    и т. н. до 6-та от Задачи за работа с масиви


  */
    class Program
    {
        static bool EqualRowElements(int[] array)
        {
            for (int i = 0; i < array.Length -1; i++)
            {
                if (array[i] == array[i + 1])
                    return true;
            }
            return false;
        }
        static bool IsSorted(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                if (array[i] > array[i + 1])
                    return false;
            }
            return true;
        }
        static bool EqualCountPositivesNegatives(int[] array)
        {
            int countPositives = 0;
            int countNegatives = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] > 0)
                    countPositives++;
                if (array[i] < 0)
                    countNegatives++;
            }
            if (countNegatives == countPositives)
                return true;
            else
                return false;
        }
        static int CountVar(int[]array, int x)
        {
            int count = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == x)
                    count++;
            }
            return count;
        }
        static int Max(int[] array)
        {
            int max = int.MinValue; //int max = array[0];
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] > max)
                    max = array[i];
            }
            return max;
        }
        static void ArrayRandomData(int[] array)
        {
            Random r = new Random();
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = r.Next(-20, 20);
            }
        }        
        static int Sum(int[] array)
        {
            int sum = 0;
            for (int i = 0; i < array.Length; i++)
            {
                sum += array[i];
            }
            return sum;
        }
        static double Average(int[] array)
        {
            return (double)Sum(array) / array.Length;
        }
        static int CountBiggerThenAverage(int[] array)
        {
            int count = 0;
            double average = Average(array);
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] > average)
                    count++;
            }
            return count;
        }
        static void Main(string[] args)
        {
            Random r = new Random();
            int n = r.Next(3, 20);
            int[] A = new int[n];
            Console.Write("Enter variable x = ");
            int x = int.Parse(Console.ReadLine());
            ArrayRandomData(A);
            Console.WriteLine(String.Join(' ',A));
            Console.WriteLine(EqualRowElements(A));
            Console.WriteLine(IsSorted(A));
            Console.WriteLine(EqualCountPositivesNegatives(A));
            Console.WriteLine(CountVar(A, x));
            Console.WriteLine(CountBiggerThenAverage(A));
            Console.WriteLine(CountVar(A, Max(A)));

            int[] B = { -33, -15, -12, 0, 7, 7, 16, 16, 16 };
            Console.WriteLine(EqualRowElements(B));
            Console.WriteLine(IsSorted(B));
            Console.WriteLine(EqualCountPositivesNegatives(B));
            Console.WriteLine(CountVar(B, x));
            Console.WriteLine(CountBiggerThenAverage(B));
            Console.WriteLine(CountVar(B, Max(B)));



        }
    }
}
