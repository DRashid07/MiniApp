using DemoProject.Models;

namespace DemoProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            student.Name = "John";
            student.SurName = "Doe";
            student.Age = 20;
            student.Point = 85.5;
            student.ShowInfo();
            Student student1 = new Student();
            student1.Name = "Jane";
            student1.SurName = "Smith";
            student1.Age = 22;
            student1.Point = 90.0;
            student1.ShowInfo();
            student.OperatorCompare(student1);
            Student student2 = new Student();
            student2.Name = "Alice";
            student2.SurName = "Johnson";
            student2.Age = 21;
            student2.Point = 78.0;
            student2.ShowInfo();
            Student student3 = new Student();
            student3.Name = "Bob";
            student3.SurName = "Brown";
            student3.Age = 23;
            student3.Point = 88.5;
            student3.ShowInfo();
            student2.OperatorCompare(student3);
            Group group = new Group( student);
            group.ShowGroupInfo();
            group.AddStudentToGroup(student1);
            group.AddStudentToGroup(student2);
            group.GetAllStudents();
            group.SortByPoint();
            Group group1 = new Group(student3);


        }
    }
}
