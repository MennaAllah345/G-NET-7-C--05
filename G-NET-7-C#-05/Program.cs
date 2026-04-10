using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_7_C_05
{

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1: Enums
            //Console.Write("Enter a day number (0-6): ");
            //int input = int.Parse(Console.ReadLine());

            //if (input >= 0 && input <= 6)
            //{
            //    DayOfWeek day = (DayOfWeek)input;

            //    Console.WriteLine($"Day: {day}");

            //    // Check if Weekend or Workday
            //    if (day == DayOfWeek.Saturday || day == DayOfWeek.Sunday)
            //        Console.WriteLine("It is a Weekend");
            //    else
            //        Console.WriteLine("It is a Workday");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input. Please enter a number between 0 and 6.");
            //}
            #endregion

            #region Part 2: Arrays

            #region Q1
            //Console.Write("Enter array size: ");
            //int size = int.Parse(Console.ReadLine());

            //int[] numbers = new int[size];

            //// Input elements
            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Enter element [{i}]: ");
            //    numbers[i] = int.Parse(Console.ReadLine());
            //}

            //int sum = 0;
            //int max = numbers[0];
            //int min = numbers[0];

            //// Calculate sum, max, min
            //foreach (int num in numbers)
            //{
            //    sum += num;

            //    if (num > max)
            //        max = num;

            //    if (num < min)
            //        min = num;
            //}

            //double average = (double)sum / size;

            //// Reverse array manually
            //int[] reversed = new int[size];
            //int j = 0;

            //for (int i = size - 1; i >= 0; i--)
            //{
            //    reversed[j] = numbers[i];
            //    j++;
            //}

            //// Output results
            //Console.WriteLine($"Sum = {sum}");
            //Console.WriteLine($"Average = {average}");
            //Console.WriteLine($"Max = {max}");
            //Console.WriteLine($"Min = {min}");

            //Console.Write("Reversed = ");
            //foreach (int num in reversed)
            //{
            //    Console.Write(num + " ");
            //}
            #endregion

            #region Q2
            //int[,] grades = new int[3, 4];
            //double totalSum = 0;

            //// Input grades
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"Enter grades for Student {i + 1}:");

            //    for (int j = 0; j < 4; j++)
            //    {
            //        Console.Write($"Subject {j + 1}: ");
            //        grades[i, j] = int.Parse(Console.ReadLine());
            //    }
            //}

            //Console.WriteLine();

            //// Calculate each student's average
            //for (int i = 0; i < 3; i++)
            //{
            //    int sum = 0;

            //    for (int j = 0; j < 4; j++)
            //    {
            //        sum += grades[i, j];
            //        totalSum += grades[i, j];
            //    }

            //    double average = (double)sum / 4;
            //    Console.WriteLine($"Student {i + 1} Average = {average}");
            //}

            //// Overall average
            //double overallAverage = totalSum / (3 * 4);
            Console.WriteLine($"Overall Class Average = {overallAverage}");

            //==> Explanation
            //A 2D array[3, 4] is used to store grades(3 students × 4 subjects)
            //Nested loops are used to:
            //- Read input
            //- Calculate each student's average
            //A total sum is maintained to compute the overall class average
            #endregion

            #region Q3
            //int attempts = 0;
            //bool isValid = false;

            //do
            //{
            //    Console.Write("Enter password: ");
            //    string password = Console.ReadLine();

            //    bool hasUpper = false;
            //    bool hasDigit = false;
            //    bool hasSpace = false;

            //    // Check characters using foreach
            //    foreach (char c in password)
            //    {
            //        if (char.IsUpper(c))
            //            hasUpper = true;

            //        if (char.IsDigit(c))
            //            hasDigit = true;

            //        if (char.IsWhiteSpace(c))
            //            hasSpace = true;
            //    }

            //    bool lengthValid = password.Length >= 8;

            //    if (lengthValid && hasUpper && hasDigit && !hasSpace)
            //    {
            //        Console.WriteLine("Password accepted!");
            //        isValid = true;
            //        break;
            //    }
            //    else
            //    {
            //        Console.WriteLine("Invalid password. Issues:");

            //        if (!lengthValid)
            //            Console.WriteLine("- Must be at least 8 characters");

            //        if (!hasUpper)
            //            Console.WriteLine("- Must contain at least one uppercase letter");

            //        if (!hasDigit)
            //            Console.WriteLine("- Must contain at least one digit");

            //        if (hasSpace)
            //            Console.WriteLine("- Must not contain spaces");
            //    }

            //    attempts++;

            //} while (attempts < 5);

            //if (!isValid)
            //{
            //    Console.WriteLine("Account locked");
            //}


            #endregion


            #endregion


        }
    }
}