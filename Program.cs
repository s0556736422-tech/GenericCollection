using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace GenerucCollection
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
           // Student s;
           // string n="";
           // int min = 120;
           // Dictionary<int, List<Student>> school=new Dictionary<int, List<Student>>();
           // int d;
           // Console.WriteLine("enter id, name, age, class for student for stop enter -1 for start enter 0");
           //d=int.Parse(Console.ReadLine());
           // while (d ==0)
           // {s=new Student(Console.ReadLine(),Console.ReadLine(),int.Parse(Console.ReadLine()), int.Parse(Console.ReadLine()));
           // s.AddStudent(s,school);
           //  Console.WriteLine("enter id, name, age, class for student for stop enter -1 for start enter 0");
           //  d = int.Parse(Console.ReadLine());
           // }
           // foreach (var c in school)
           // {
           //     foreach (var s1 in c.Value)
           //     {
           //         if (s1.getAge() < min)
           //         {
           //             min=s1.getAge();
           //             n=s1.getName();
           //         }

           //     }
           //     Console.WriteLine("the smallest student in class" + c.Key + " is:" + n);
           //     n = "";
           //     min = 120;
           // }
           string c = "abcdefg";
          c= ex2.reve(c);
           Console.WriteLine(c);
            ex3 s=new ex3();
            s.add('{');
            s.add('[');
            s.add(']');
            s.add('(');
            s.add('[');
            s.add(']');
            s.add(')');
            s.add('}');
            Console.WriteLine(s.add('}'));


        }
    }
}
