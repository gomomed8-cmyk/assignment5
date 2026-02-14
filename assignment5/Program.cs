using assignment5;
using System;

class Program
{
    /* #region Q4 : Basic Calculator Functions
     static double Add(double x, double y) => x + y;
     static double Subtract(double x, double y) => x - y;
     static double Multiply(double x, double y) => x * y;
     static double Divide(double x, double y)
     {
         if (y == 0)
         {
             Console.WriteLine("Error: Division by zero is not allowed.");
             return 0;
         }
         return x / y;
     } 
     #endregion
    */

    /*#region Q5: Circle Calculator with out

    static void CalculateCircle(double radius, out double area, out double circumference)
    {
        area = Math.PI * radius * radius;
        circumference = 2 * Math.PI * radius;
    }

    #endregion
    */
    static void Main()
    {

        /*#region Q1 : Day of the Week
        
        Console.Write("Enter a day number (1-7): ");
        int dayNumber = int.Parse(Console.ReadLine());

        switch (dayNumber)
        {
            case 1:
                Console.WriteLine("Day: Saturday");
                Console.WriteLine("It's the Weekend");
                break;

            case 3:
                Console.WriteLine("Day: Monday");
                Console.WriteLine("It's a Workday");
                break;

            case 2:
            case 4:
            case 5:
            case 6:
            case 7:
                DayOfWeek day = (DayOfWeek)dayNumber;
                Console.WriteLine($"Day: {day}");
                break;

            default:
                Console.WriteLine("Invalid day number");
                break;
        }
        #endregion*/

        /*#region Q2 : Array Statistics
        Console.Write("Enter array size: ");
        int size = int.Parse(Console.ReadLine());

        int[] arr = new int[size];

        for (int i = 0; i < size; i++)
        {
            Console.Write($"Enter element [{i}]: ");
            arr[i] = int.Parse(Console.ReadLine());
        }

        int sum = 0;
        int max = arr[0];
        int min = arr[0];

        for (int i = 0; i < size; i++)
        {
            sum += arr[i];

            if (arr[i] > max)
                max = arr[i];

            if (arr[i] < min)
                min = arr[i];
        }

        double average = (double)sum / size;

        Console.WriteLine("\nSum = " + sum);
        Console.WriteLine("Average = " + average);
        Console.WriteLine("Max = " + max);
        Console.WriteLine("Min = " + min);

        Console.Write("Reverse = ");
        for (int i = size - 1; i >= 0; i--)
        {
            Console.Write(arr[i]);

            if (i != 0)
                Console.Write(", "); 
            #endregion
        */

        /*#region Q3 : Student Grades Matrix
        int[,] grades = new int[3, 4];

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"\nEnter grades for Student {i + 1}:");

            for (int j = 0; j < 4; j++)
            {
                Console.Write($"Subject {j + 1}: ");
                grades[i, j] = int.Parse(Console.ReadLine());
            }
        }

        double classSum = 0;

        for (int i = 0; i < 3; i++)
        {
            int studentSum = 0;

            for (int j = 0; j < 4; j++)
            {
                studentSum += grades[i, j];
            }

            double studentAverage = (double)studentSum / 4;
            Console.WriteLine($"\nStudent {i + 1} Average = {studentAverage}");

            classSum += studentSum;
        }

        double classAverage = classSum / (3 * 4);

        Console.WriteLine($"\nOverall Class Average = {classAverage}");

        #endregion
        */

        /* #region Q4 : Basic Calculator Functions


         Console.Write("Enter first number: ");

         double num1 = double.Parse(Console.ReadLine());

         Console.Write("Enter second number: ");
         double num2 = double.Parse(Console.ReadLine());

         Console.Write("Enter operation (+, -, *, /): ");
         char op = char.Parse(Console.ReadLine());

         double result = 0;

         switch (op)
         {
             case '+':
                 result = Add(num1, num2);
                 break;
             case '-':
                 result = Subtract(num1, num2);
                 break;
             case '*':
                 result = Multiply(num1, num2);
                 break;
             case '/':
                 result = Divide(num1, num2);
                 break;
             default:
                 Console.WriteLine("Invalid operation!");
                 return;
         }

         Console.WriteLine($"Result = {result}");

         #endregion
        */

        /*#region Q5: Circle Calculator with out

        Console.Write("Enter the radius of the circle: ");
        double radius = double.Parse(Console.ReadLine());

        double area, circumference;

        CalculateCircle(radius, out area, out circumference);

        Console.WriteLine($"Area = {area:F2}");
        Console.WriteLine($"Circumference = {circumference:F2}");

        #endregion
        */

        #region Create a new Console Application project
        const int numStudents = 5;
        int[] scores = new int[numStudents];

        for (int i = 0; i < numStudents; i++)
        {
            Console.Write($"Enter score for Student {i + 1}: ");
            scores[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nStudent Scores and Grades:");

        for (int i = 0; i < numStudents; i++)
        {
            Grade grade = ToGetGrade(scores[i]);
            Console.WriteLine($"Student {i + 1}: Score = {scores[i]}, Grade = {grade}");
        }

        double average = CalculateAverage(scores);
        Console.WriteLine($"\nClass Average = {average:F2}");

        int min, max;
        GetMinMax(scores, out min, out max);
        Console.WriteLine($"Minimum Score = {min}");
        Console.WriteLine($"Maximum Score = {max}");
    }

    static Grade ToGetGrade(int score)
    {
        if (score >= 90) return Grade.A;
        else if (score >= 80) return Grade.B;
        else if (score >= 70) return Grade.C;
        else if (score >= 60) return Grade.D;
        else return Grade.F;
    }

    static double CalculateAverage(int[] scores)
    {
        int sum = 0;
        foreach (int score in scores)
            sum += score;
        return (double)sum / scores.Length;
    }

    static void GetMinMax(int[] scores, out int min, out int max)
    {
        min = scores[0];
        max = scores[0];
        foreach (int score in scores)
        {
            if (score < min) min = score;
            if (score > max) max = score;
        } 
        #endregion

    }
}