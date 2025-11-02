
namespace Task_2.Models
{
    internal class Group
    {
        public int No { get; private set; }
        public string StudentArray { get; set; }

        public void AddStudent(string student)
        {
            StudentArray = student;
            Console.WriteLine("Student added to group " + No);
        }
        public void GetAllStudents(string student) 
        {
            Console.WriteLine("Students in group " + No + ": " + student);
        }
}
