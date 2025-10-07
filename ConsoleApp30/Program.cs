using System;
using System.Linq;

public interface IStudent
{
    double GetAverageGrade();
    string GetCourseInfo();
}

public class Student : IStudent
{
    public string Name { get; set; }
    public double[] Grades { get; set; }
    public string Course { get; set; }

    public Student(string name, double[] grades, string course)
    {
        Name = name;
        Grades = grades;
        Course = course;
    }

    public double GetAverageGrade() => Grades.Average();

    public string GetCourseInfo() => Course;
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Введите имя студента:");
        string name = Console.ReadLine();

        Console.WriteLine("Введите оценки студента через запятую:");
        double[] grades = Console.ReadLine().Split(',').Select(double.Parse).ToArray();

        Console.WriteLine("Введите название курса:");
        string course = Console.ReadLine();

        IStudent student = new Student(name, grades, course);
        Console.WriteLine($"Средний балл: {student.GetAverageGrade()}");
        Console.WriteLine($"Курс: {student.GetCourseInfo()}");
    }
}