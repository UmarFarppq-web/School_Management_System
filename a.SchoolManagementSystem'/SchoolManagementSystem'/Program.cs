using System;

namespace SchoolManagementSystem.Models
{
    public class Person
    {
        string name, gmail;
        int age;

        public Person()
        {
            name = "";
            gmail = "";
            age = 0;
        }

        public Person(string name, int age, string gmail)
        {
            this.name = name;
            this.age = age;
            this.gmail = gmail;
        }

        public void setname(string name)
        {
            this.name = name;
        }

        public void setage(int age)
        {
            if (age > 0)
            {
                this.age = age;
            }
        }

        public void setgmial(string gmail)
        {
            this.gmail = gmail;
        }

        public string getName()
        {
            return name;
        }

        public int getAge()
        {
            return age;
        }

        public string getGmail()
        {
            return gmail;
        }
    }

    public class Student : Person
    {
        string subject, Grade;
        int rollnumn;

        public Student(string name, int age, string gmail, string subjecy, string grade, int rollnumn)
            : base(name, age, gmail)
        {
            this.subject = subjecy;
            this.Grade = grade;
            this.rollnumn = rollnumn;
        }

        public void setsubjecy(string subjecy)
        {
            this.subject = subjecy;
        }

        public void setGrade(string grade)
        {
            this.Grade = grade;
        }

        public void setrollnumn(int rollnumn)
        {
            this.rollnumn = rollnumn;
        }

        public string getsubjecy()
        {
            return subject;
        }

        public string getGrade()
        {
            return Grade;
        }

        public int getrollnumn()
        {
            return rollnumn;
        }
    }

    public class Teacher : Person
    {
        string subject;
        int salary;

        public Teacher(string name, int age, string gmail, string subject, int salary)
            : base(name, age, gmail)
        {
            this.subject = subject;
            this.salary = salary;
        }

        public void setsubject(string subject)
        {
            this.subject = subject;
        }

        public void setsalary(int salary)
        {
            this.salary = salary;
        }

        public string getsubject()
        {
            return subject;
        }

        public int getsalary()
        {
            return salary;
        }
    }
}
