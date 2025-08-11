using SchoolManagementSystem_.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SchoolManagementSystem_.Models
{
    public class Course
    {
        public string C_Name;
        public string course_ID;
        public string credits;
        List<Course> courses = new List<Course>();

        // This constructor is used for making a new course with name, ID, and credits
        public Course(string C_Name, string course_ID, string credits)
        {
            this.C_Name = C_Name;
            this.credits = credits;
            this.course_ID = course_ID;
            this.courses = new List<Course>();
        }

        // This function is used for returning the course ID
        public string get_ID()
        {
            return course_ID;
        }
        public string get_Credits()
        {
            return credits;
        }

        // This function is used for printing course details
        public override string ToString()
        {
            return "----- Course Information -----\n" +
                   "Course Name : " + C_Name + "\n" +
                   "Course ID   : " + course_ID + "\n" +
                   "Credits     : " + credits + "\n" +
                   "------------------------------";
        }
    }
}
