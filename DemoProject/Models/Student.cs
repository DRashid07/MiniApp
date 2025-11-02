using DocumentFormat.OpenXml.Wordprocessing;

namespace DemoProject.Models
{
    internal class Student
    {
        public  static int Id { get; private set; }
        public  string Name { get; set ; }
        public string SurName { get; set; }
        public int Age { get; set; }
        public  double Point { get; set; }
        public void Add(Student student)
        {
            string fullName = Name + " " + SurName;
            string age= Age.ToString();
            string point= Point.ToString();
        }
        public void ShowInfo()
        {
            Console.WriteLine(Id+" "+Name+" "+SurName+" "+ Age+" "+Point);
            Id++;
            
        }
        public void OperatorCompare(Student other)
        {
            if (this.Point > other.Point)
            {
                Console.WriteLine($"{this.Name} has a higher point than {other.Name}");
            }
            else if (this.Point < other.Point)
            {
                Console.WriteLine($"{other.Name} has a higher point than {this.Name}");
            }
            else
            {
                Console.WriteLine($"{this.Name} and {other.Name} have the same point");
            }
        }

    }
}
