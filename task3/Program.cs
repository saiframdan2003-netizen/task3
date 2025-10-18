using System.Collections.Generic;

namespace task3
{
    class student_maanger
    {
        public List<Student> students = new List<Student>();
        public List<course> courses = new List<course>();
        public List<instructor> instructors = new List<instructor>();


        public bool Adding_student(Student s)
        {
            if (students.Contains(s))
                return false;
            else
            {
                students.Add(s);
                return true;
            }
        }
        public bool Adding_course(course c)
        {
            if (courses.Contains(c))
                return false;
            else
            {
                courses.Add(c);
                return true;
            }
        }
        public bool Adding_instructor(instructor i)
        {
            if (instructors.Contains(i))
                return false;
            else

                instructors.Add(i);
            return true;



        }

        public Student Find_Student(int student_id, Student name)
        {
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].Id == student_id || students.Contains(name))

                    Console.WriteLine("student is found");
                return students[i];
            }
            Console.WriteLine("not found");
            return null;


        }
        public course Find_Course(int c_id)
        {
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].CourseId == c_id)

                    Console.WriteLine("course is found");
                return courses[i];


            }
            Console.WriteLine("not found");
            return null;
        }
        public instructor Find_Instructor(int i_id)
        {
            for (int i = 0; i < instructors.Count; i++)
            {
                if (instructors[i].InstructorId == i_id)

                {
                    Console.WriteLine("instructor is found");
                    return instructors[i];
                }

            }
            Console.WriteLine("no");
            return null;
        }
        public bool EnrollStudentInCourse(int student_id, int co_id)
        {
            if (Find_Student != null && Find_Course != null)

                return true;
            else
                return false;
        }

    }
    public class instructor
    {
        public int InstructorId;
        public string Name;
        public string Specialization;

        public instructor(int instructorId, string name, string specialization)
        {
            InstructorId = instructorId;
            Name = name;
            Specialization = specialization;
        }

        public string printDetails()
        {
            return $"Instructor ID: {InstructorId}, Name: {Name}, Specialization: {Specialization}";
        }

    }
    public class course
    {
        public int CourseId;
        public string Titie;
        public instructor Instructor;
        List<course> Courses = new(); 

        public course(int courseId, string titie, instructor instructor)
        {
            CourseId = courseId;
            Titie = titie;
            Instructor = instructor;
        }
       public string printDetails()
        {
            return $"Course ID: {CourseId}, Title: {Titie}, Instructor: {Instructor.Name}";
        }

        public bool Adding_Course(course course)
        {
            if (course != null)
            {
                Courses.Add(course);
                return true;
            }
            return false;
        }

    }
    public class Student
    {
        public int Id;
        public string Name;
        public int Age;
        public List<course> Courses = new(); 
        public List<Student> students = new(); 

        public Student(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }
       public string Printinfo()
        {
            return $"Student ID: {Id}, Name: {Name}, Age: {Age}";
        }
        public bool student_course(course course)
        {
            if (course == null)
                return false;

            for (int i = 0; i < Courses.Count; i++)
            {
                if (Courses[i].CourseId == course.CourseId)
                    return false;
            }

            Courses.Add(course);
            return true;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {


            Student student_1 = new(1, "saif mohamed", 21);
            Student student_2 = new(2, "mohamed nasser", 21);
            Student student_3 = new(6, "kareem adel", 21);
            instructor instructor_1 = new(21,"ahmed gamal","mathmatics");
            instructor instructor_2 = new(22,"ramdan","bio");
            instructor instructor_3 = new(44,"ds","ss" );
            course calculas_1 = new(101, "math", instructor_1);
            course calculas_2 = new(11, "PHYSICS", instructor_1);
            course calculas_3 = new(112, "PYSICS", instructor_1);
            student_1.student_course(calculas_3);
            student_1.Courses.Add(calculas_1);

            student_1.students.Add(student_1);
            student_2.students.Add(student_2);
            student_3.students.Add(student_3);
            calculas_1.Adding_Course(calculas_1);
            calculas_2.Adding_Course(calculas_2);
            student_1.student_course(calculas_1);
            student_maanger manager = new student_maanger();
            manager.Find_Instructor(21);
            manager.Find_Course(11);
            Console.WriteLine(manager.EnrollStudentInCourse(2, 11));
            manager.Adding_instructor(instructor_1);
            Console.WriteLine(manager.EnrollStudentInCourse(2, 112));

        }
    }
}
