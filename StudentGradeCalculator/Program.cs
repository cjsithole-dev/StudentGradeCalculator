
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradeCalculator
{
    class Program
    {
        static List<CStudent> students = new List<CStudent>();

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
                
            Console.WriteLine("Student Grade Calculator");
            Console.WriteLine("".PadLeft(50,'='));

            bool exitRequested = false;
            
            string sInput = "";
            do
            {
                Console.WriteLine("\nEnter the student information below. Press 'X' to exit");

                Console.Write("\tStudent name: ");
                sInput = Console.ReadLine();

                if (sInput.ToUpper() != "X")
                {
                    /*3.2*/
                    Console.Write("\nEnter student name (or 'X' to finish): ");
                    string studentName = Console.ReadLine();

                    if (studentName.ToUpper() == "X")
                        break;

                    CStudent student = new CStudent();
                    student.Name = studentName; // assign entered name

                    bool studentEntryComplete = false;

                    do
                    {
                        Console.Write("\tEnter test score (or 'done' to finish): ");
                        sInput = Console.ReadLine().Trim();

                        if (sInput.ToLower() == "done")
                        {
                            studentEntryComplete = true;
                        }
                        else if (/*3.3*/ int.TryParse(sInput, out int score) && score >= 0 && score <= 100)
                        {
                            /*3.3*/
                         student.AddTestScore(score);
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\tInvalid test score. Please enter a valid number between 0 and 100.");
                            Console.ForegroundColor = ConsoleColor.Black;
                        }
                    } while (!studentEntryComplete);

                    /*3.4*/
                    // When user types "done"
                    students.Add(student);

                }
                else
                {
                    exitRequested = true;
                }
            }
            while (!exitRequested);

            Console.WriteLine();
            Console.WriteLine("Student Grade Report:");
            Console.WriteLine("".PadLeft(50, '-'));

            /*3.5*/
            Console.WriteLine("\n=== Student Grade Report ===");
            foreach (CStudent s in students)
            {
                Console.WriteLine($"{s.Name} - Average Score: {s.CalculateAverageScore():F2}");
            }


            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
