using SchoolManagementSystem_.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;

namespace SchoolManagementSystem_.Models
{
    public class Department : Course
    {
        int department_ID;
        string department_Name;

        List<Course> courses;
        List<Student> students;
        List<Teacher> teachers;

        public Department(string C_Name, string course_ID, string credits, int department_ID, string department_Name)
            : base(C_Name, course_ID, credits)
        {
            this.department_ID = department_ID;
            this.department_Name = department_Name;
            courses = new List<Course>();
            students = new List<Student>();
            teachers = new List<Teacher>();
        }

        public void addcourse(Course course)
        {
            try
            {
                courses.Add(course);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in addcourse method.");
                Console.WriteLine(ex.Message);
            }
        }

        public void AssignCourseToStudent(Student student, Course course)
        {
            try
            {
                student.subject = course.C_Name;
                students.Add(student);
                Console.WriteLine("Course '" + course.C_Name + "' assigned to student " + student.name);
                writeToFilecoursedata_student(student);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in AssignCourseToStudent method.");
                Console.WriteLine(ex.Message);
            }
        }

        public void AssignCourseToTeacher(Teacher teacher, Course course)
        {
            try
            {
                teacher.subject = course.C_Name;
                teachers.Add(teacher);
                Console.WriteLine("Course '" + course.C_Name + "' assigned to teacher " + teacher.name);
                WriteToFile_Teacherupdateddata(teacher);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in AssignCourseToTeacher method.");
                Console.WriteLine(ex.Message);
            }
        }

        public void search_Course_By_ID(string courseId)
        {
            try
            {
                bool found = false;
                for (int i = 0; i < courses.Count; i++)
                {
                    if (courses[i].get_ID() == courseId)
                    {
                        Console.WriteLine($"FOUND: {courses[i].ToString()}");
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    Console.WriteLine("Course not found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in search_Course_By_ID method.");
                Console.WriteLine(ex.Message);
            }
        }

        public void updatecoures(string courseId, Course updatedcourse)
        {
            try
            {
                bool updated = false;
                for (int i = 0; i < courses.Count; i++)
                {
                    if (courses[i].get_ID() == courseId)
                    {
                        courses[i] = updatedcourse;
                        Console.WriteLine("Course updated successfully.");
                        updated = true;
                        break;
                    }
                }
                if (!updated)
                {
                    Console.WriteLine("Course not found for update.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in updatecoures method.");
                Console.WriteLine(ex.Message);
            }
        }

        public void deletecourse(string courseId)
        {
            try
            {
                bool deleted = false;
                for (int i = 0; i < courses.Count; i++)
                {
                    if (courses[i].get_ID() == courseId)
                    {
                        courses.RemoveAt(i);
                        Console.WriteLine("Course deleted successfully.");
                        deleted = true;
                        break;
                    }
                }
                if (!deleted)
                {
                    Console.WriteLine("Course not found for deletion.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in deletecourse method.");
                Console.WriteLine(ex.Message);
            }
        }

        public void getalldata()
        {
            try
            {
                if (courses.Count == 0)
                {
                    Console.WriteLine("No courses available.");
                }
                else
                {
                    Console.WriteLine("\n--- List of Courses ---");
                    for (int i = 0; i < courses.Count; i++)
                    {
                        Console.WriteLine(courses[i].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in getalldata method.");
                Console.WriteLine(ex.Message);
            }
        }

        public override string ToString()
        {
            return $"Department Name: {department_Name}, Department ID: {department_ID}";
        }

        public void writeToFilecoursedata_student(Student student)
        {
            try
            {
                string fileName = "data.txt";
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

                if (!students.Contains(student))
                    students.Add(student);

                List<string> lines = new List<string>();
                foreach (var st in students)
                {
                    string strStudentData = "student: " + st.name + "," + st.age + "," + st.gmail + "," + st.subject + "," + st.rollnum;
                    lines.Add(strStudentData);
                }

                File.WriteAllLines(filePath, lines);

                Console.WriteLine("Student course data written to file successfully (no duplicates).");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in writeToFilecoursedata_student method.");
                Console.WriteLine(ex.Message);
            }
        }

        public void WriteToFile_Teacherupdateddata(Teacher teacher)
        {
            try
            {
                string fileName = "data.txt";
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

                if (!teachers.Contains(teacher))
                    teachers.Add(teacher);

                List<string> lines = new List<string>();
                foreach (var th in teachers)
                {
                    string strTeacherData = "teacher: " + th.name + "," + th.age + "," + th.gmail + "," + th.subject + "," + th.salary;
                    lines.Add(strTeacherData);
                }

                File.WriteAllLines(filePath, lines);

                Console.WriteLine("Teacher course data written to file successfully (no duplicates).");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in WriteToFile_Teacherupdateddata method.");
                Console.WriteLine(ex.Message);
            }
        }

        // ✅ NEW - Save all courses to file
        public void WriteToFile_CourseData()
        {
            try
            {
                string fileName = "data.txt";
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

                List<string> lines = new List<string>();
                foreach (var course in courses)
                {
                    string strCourseData = "course: " + course.C_Name + "," + course.get_ID() + "," + course.get_Credits();
                    lines.Add(strCourseData);
                }

                File.WriteAllLines(filePath, lines);
                Console.WriteLine("Course data written to file successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in WriteToFile_CourseData method.");
                Console.WriteLine(ex.Message);
            }
        }

        // ✅ NEW - Read courses from file
        public void ReadFromFile_CourseData()
        {
            try
            {
                string fileName = "data.txt";
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

                if (File.Exists(filePath))
                {
                    string[] lines = File.ReadAllLines(filePath);
                    foreach (string line in lines)
                    {
                        if (line.StartsWith("course: "))
                        {
                            string[] parts = line.Substring(8).Split(',');
                            if (parts.Length == 3)
                            {
                                Course course = new Course(parts[0], parts[1], parts[2]);
                                courses.Add(course);
                                Console.WriteLine("Loaded Course: " + parts[0] + " (ID: " + parts[1] + ", Credits: " + parts[2] + ")");
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("No course file found to read from.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in ReadFromFile_CourseData method.");
                Console.WriteLine(ex.Message);
            }
        }
    }
}
