using System;
using StudentDataLibrary;

namespace StudentConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentGrades class1 = new StudentGrades();
            StudentGrades class2 = new StudentGrades();
            StudentGrades mergedClass = null;

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n===== Student Grades Management System =====");
                Console.WriteLine("1. Create and enter student data (Class 1)");
                Console.WriteLine("2. Display student data (Class 1)");
                Console.WriteLine("3. Calculate average of a student (Class 1)");
                Console.WriteLine("4. Calculate total sum of grades (Class 1)");
                Console.WriteLine("5. Create and enter student data (Class 2)");
                Console.WriteLine("6. Merge two classes using + operator");
                Console.WriteLine("7. Compare two classes using == operator");
                Console.WriteLine("8. Exit");
                Console.Write("Choose option: ");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter number of students: ");
                        int count1 = int.Parse(Console.ReadLine());
                        class1.Initialize(count1);
                        class1.PopulateGrades();
                        break;

                    case 2:
                        class1.DisplayGrades();
                        break;
                    case 3:
                        Console.Write("Enter student number: ");
                        int index = int.Parse(Console.ReadLine()) - 1;
                        Console.WriteLine("Average = " + class1.GetAverageGrade(index));
                        break;
                    case 4:
                        Console.WriteLine("Total Sum = " + class1.GetTotalSum());
                        break;
                    case 5:
                        Console.Write("Enter number of students: ");
                        int count2 = int.Parse(Console.ReadLine());
                        class2.Initialize(count2);
                        class2.PopulateGrades();
                        break;
                    case 6:
                        mergedClass = class1 + class2;
                        Console.WriteLine("Classes merged successfully!");
                        mergedClass.DisplayGrades();
                        break;

                    case 7:
                        if (class1 == class2)
                            Console.WriteLine("Classes are identical.");
                        else
                            Console.WriteLine("Classes are different.");
                        break;

                    case 8:
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
