using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenerucCollection
{
    public class Student
    {
        private string id;
        private string name;
        private int age;
        private int clas;
        public Student(string id, string name, int age, int clas)
        {
            this.id = id;
            this.name = name;
            this.age = age;
            this.clas = clas;
        }
        public int getAge() { return age; }
        public string getName() {  return name; }

        public void AddStudent(Student student, Dictionary<int, List<Student>> school)
        {
            if (school.ContainsKey(student.clas))
            {
                school[student.clas].Add(student);

            }
            else
            {
                school.Add(student.clas,new List<Student> { student });
            }
        }
    }
}
