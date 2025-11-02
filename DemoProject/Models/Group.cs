namespace DemoProject.Models
{
    internal class Group
    {
        public int GroupName { get; private set; } = 101;
        public Student Student { get; set; }

        public Group(int groupName)
        {
            GroupName = groupName;
            
        }
        public Group(Student student)
        {
            Student = student;
            
        }
        public void ShowGroupInfo()
        {
            Console.WriteLine($"Group Name: {GroupName}");
            Student.ShowInfo();
            GroupName++;
        }
        public void AddStudentToGroup(Student student)
        {
            Student = student;
        }
        public void GetAllStudents()
        {
            Console.WriteLine($"Group Name: {GroupName}");
            Student.ShowInfo();
        }

        public void SortByPoint()
        {
           if (Student.Point < Student.Point)
            {
                Console.WriteLine($"{Student.Name} bundan azdir {Student.Name}");
            }
            else if (Student.Point > Student.Point)
            {
                Console.WriteLine($"{Student.Name} bundan coxdur {Student.Name}");
            }
            else
            {
                Console.WriteLine($"{Student.Name} ve {Student.Name} eynidir");
            }
        }


    }
}




    
