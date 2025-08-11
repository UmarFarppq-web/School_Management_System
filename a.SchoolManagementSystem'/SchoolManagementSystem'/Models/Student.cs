using SchoolManagementSystem_.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace SchoolManagementSystem_.Models
{
    // this is the child class of BASE person class which will use the varaible of BASE ( PERSON) class
    public class Student : Person, IAssignable
    {
        public string subject;
        public string grade;
        public int rollnum;
        private List<Course> courses;
        private string rollnum1;

        public Student(string name, int age, string gmail, string subject, string grade, int rollnumn)
            : base(name, age, gmail)
        {
            this.subject = subject;
            this.grade = grade;
            this.rollnum = rollnumn;
            this.courses = new List<Course>();
        }

        public Student(string name, int age, string gmail, string subject, string rollnum1) : base(name, age, gmail)
        {
            this.subject = subject;
            this.rollnum1 = rollnum1;
        }

        // this function is used to set subject of student
        public void setsubject(string subject)
        {
            this.subject = subject;
        }

        // this function is used to set grade of student
        public void setGrade(string grade)
        {
            this.grade = grade;
        }

        // this function is used to set roll number of student
        public void setrollnumn(int rollnumn)
        {
            this.rollnum = rollnumn;
        }

        // this function return subject of student
        public string getsubject()
        {
            return subject;
        }

        // this function return grade of student
        public string getGrade()
        {
            return grade;
        }

        // this function return roll number of student
        public int getrollnumn()
        {
            return rollnum;
        }

        // this function from interface, assign course to student
        public void AssignCourse(Course course)
        {
            courses.Add(course);
        }

        // this function show all information of student on screen
        public override void displayinfo()
        {
            Console.WriteLine("----- Student Information -----");
            Console.WriteLine("Roll No : " + rollnum);
            Console.WriteLine("Name    : " + name);
            Console.WriteLine("Age     : " + age);
            Console.WriteLine("Email   : " + gmail);
            Console.WriteLine("Subject : " + subject);
            Console.WriteLine("Grade   : " + grade);
            Console.WriteLine("-------------------------------");
        }

        internal void Add(Student student)
        {
            throw new NotImplementedException();
        }
    }
}
