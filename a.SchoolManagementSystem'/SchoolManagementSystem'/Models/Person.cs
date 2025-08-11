using System;
using System.Collections.Generic;

namespace SchoolManagementSystem_.Models
{
    public abstract class Person
    {
        public string name, gmail;
        public int age;

        // list of courses that person has
        public List<Course> courses;

        // this is default constructor
        public Person()
        {
        }

        // this is parameter constructor, it get name, age, gmail
        public Person(string name, int age, string gmail)
        {
            this.name = name;
            this.age = age;
            this.gmail = gmail;
            this.courses = new List<Course>();
        }

        // this function set name
        public void setName(string name)
        {
            this.name = name;
        }

        // this function set age but only if age is more than 0
        public void setAge(int age)
        {
            if (age > 0)
                this.age = age;
        }

        // this function set gmail
        public void setGmail(string gmail)
        {
            this.gmail = gmail;
        }

        // this function return name
        public string getName()
        {
            return name;
        }

        // this function return age
        public int getAge()
        {
            return age;
        }

        // this function return gmail
        public string getGmail()
        {
            return gmail;
        }

        // this is abstract function, which is override in its child clasesss
        public abstract void displayinfo();
    }
}
