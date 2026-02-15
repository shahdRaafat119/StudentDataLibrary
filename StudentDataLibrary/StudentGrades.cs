using System;

namespace StudentDataLibrary
{
    public class StudentGrades
    {
        private double[][] grades;
        public int StudentCount
        {
            get { return grades?.Length ?? 0; }
        }

        public void Initialize(int studentCount)
        {
            grades = new double[studentCount][];
        }

        public void PopulateGrades()
        {
            for (int i = 0; i < grades.Length; i++)
            {
                Console.Write($"Enter number of subjects for Student {i + 1}: ");
                int subjectCount = int.Parse(Console.ReadLine());

                grades[i] = new double[subjectCount];

                for (int j = 0; j < subjectCount; j++)
                {
                    Console.Write($"Enter grade for subject {j + 1}: ");
                    grades[i][j] = double.Parse(Console.ReadLine());
                }
            }
        }
        public void DisplayGrades()
        {
            if (grades == null)
            {
                Console.WriteLine("No data available.");
                return;
            }

            for (int i = 0; i < grades.Length; i++)
            {
                Console.WriteLine($"\nStudent {i + 1}:");

                for (int j = 0; j < grades[i].Length; j++)
                {
                    Console.WriteLine($"   Subject {j + 1}: {grades[i][j]}");
                }
            }
        }
        public double GetAverageGrade(int studentIndex)
        {
            if (studentIndex < 0 || studentIndex >= grades.Length)
                throw new IndexOutOfRangeException("Invalid student index.");

            double sum = 0;

            for (int i = 0; i < grades[studentIndex].Length; i++)
                sum += grades[studentIndex][i];

            return sum / grades[studentIndex].Length;
        }
        public double GetTotalSum()
        {
            double total = 0;

            for (int i = 0; i < grades.Length; i++)
                for (int j = 0; j < grades[i].Length; j++)
                    total += grades[i][j];

            return total;
        }
        public static StudentGrades operator +(StudentGrades s1, StudentGrades s2)
        {
            StudentGrades result = new StudentGrades();
            result.Initialize(s1.StudentCount + s2.StudentCount);

            int index = 0;

            for (int i = 0; i < s1.StudentCount; i++)
                result.grades[index++] = s1.grades[i];

            for (int i = 0; i < s2.StudentCount; i++)
                result.grades[index++] = s2.grades[i];

            return result;
        }
        public static bool operator ==(StudentGrades s1, StudentGrades s2)
        {
            if (ReferenceEquals(s1, s2)) return true;
            if (s1 is null || s2 is null) return false;
            if (s1.StudentCount != s2.StudentCount) return false;

            for (int i = 0; i < s1.StudentCount; i++)
            {
                if (s1.grades[i].Length != s2.grades[i].Length)
                    return false;

                for (int j = 0; j < s1.grades[i].Length; j++)
                    if (s1.grades[i][j] != s2.grades[i][j])
                        return false;
            }

            return true;
        }

        public static bool operator !=(StudentGrades s1, StudentGrades s2)
        {
            return !(s1 == s2);
        }

        public override bool Equals(object obj)
        {
            return this == obj as StudentGrades;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}
