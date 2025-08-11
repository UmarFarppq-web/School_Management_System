using SchoolManagementSystem_.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace SchoolManagementSystem_.Models
{
    // this is the child class of BASE person class which will use the varaible of BASE ( PERSON) class
    public class Teacher : Person, IAssignable
    {
        public string subject;
        public int salary;
        private List<Course> courses;

        public Teacher(string name, int age, string gmail, string subject, int salary)
            : base(name, age, gmail)
        {
            this.subject = subject;
            this.salary = salary;
            this.courses = new List<Course>();
        }

        // This function is used to set subject for teacher
        public void setsubject(string subject)
        {
            this.subject = subject;
        }

        // This function is used to set salary for teacher
        public void setsalary(int salary)
        {
            if (salary > 0)
                this.salary = salary;
        }

        // This function gives back subject of teacher
        public string getsubject()
        {
            return subject;
        }

        // This function gives back salary of teacher
        public int getsalary()
        {
            return salary;
        }

        public string getname()
        {
            return name;
        }

        // This function is from interface. It assigns one course to teacher
        public void AssignCourse(Course course)
        {
            courses.Add(course);
        }

        // This function show full info of teacher in console
        public override void displayinfo()
        {
            Console.WriteLine("----- Teacher Information -----");
            Console.WriteLine("Name    : " + name);
            Console.WriteLine("Age     : " + age);
            Console.WriteLine("Email   : " + gmail);
            Console.WriteLine("Subject : " + subject);
            Console.WriteLine("Salary  : " + salary);
            Console.WriteLine("-------------------------------");
        }
    }
}
