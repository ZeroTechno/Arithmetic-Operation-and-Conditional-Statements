using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Quiz 1 Score:");
            double Quiz1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Quiz 2 Score:");
            double Quiz2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter MP1 Score:");
            double MP1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter MP2 Score:");
            double MP2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Attendance Score:");
            double Attendance = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Practocal Lab Exam Score:");
            double PracticalLabExam = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Major Exam Score:");
            double MajorExam = Convert.ToDouble(Console.ReadLine());

            double QuizAverage = (Quiz1 + Quiz2)/2 * 0.3;
            double MPAverage = (MP1 + MP2)/2 * 0.2;
            double AttendanceAverage = (Attendance) * 0.1;
            double ExamsAverage = ((MajorExam * 0.6) + (PracticalLabExam * 0.4)) * 0.4;

            double termGrade = QuizAverage + MPAverage + AttendanceAverage + ExamsAverage;

            Console.WriteLine("Your term grade is:" + termGrade);
           

            if (termGrade >= 97)
                termGrade = 1.00;
            else if (termGrade >= 93)
                termGrade = 1.25;
            else if (termGrade >= 89)
                termGrade = 1.50;
            else if (termGrade >= 85)
                termGrade = 1.75;
            else if (termGrade >= 82)
                termGrade = 2.00;
            else if (termGrade >= 79)
                termGrade = 2.25;
            else if (termGrade >= 76)
                termGrade = 2.50;
            else if (termGrade >= 73)
                termGrade = 2.75;
            else if (termGrade >= 70)
                termGrade = 3.00;
            else
                termGrade = 5.00;

            Console.WriteLine("Your grade in Numerical Conversion would be " + termGrade);
            Console.ReadKey();
        }
    }
}