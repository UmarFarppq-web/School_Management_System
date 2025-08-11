using SchoolManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.IO;

namespace SchoolManagementSystem_.Models
{
    internal class Student_Service
    {
        // This list is used to store all student objects
        List<Student> s = new List<Student>();

        // This function is used for adding one student in the list
        public void Adding_student(Student student)
        {
            try
            {
                s.Add(student);
                writeToFile(student);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in Adding_student method.");
                Console.WriteLine(ex.Message);
            }
        }

        // This function is used for getting all students from the list
        public List<Student> All_Student_Display()
        {
            try
            {
                return s;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in All_Student_Display method.");
                Console.WriteLine(ex.Message);
                return new List<Student>();
            }
        }

        // This function is used for updating student data by roll number
        public void Updating_Student_Id(int rollnum, Student updatedstudent)
        {
            try
            {
                for (int i = 0; i < s.Count; i++)
                {
                    if (s[i].getrollnumn() == rollnum)
                    {
                        s[i] = updatedstudent;
                    }
                }

                // After updating, we save new data to file
                writeToFile(updatedstudent);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in update method.");
                Console.WriteLine(ex.Message);
            }
        }

        // This function is used for deleting a student by roll number
        public void Deleting_Student(int rollnum)
        {
            try
            {
                for (int i = 0; i < s.Count; i++)
                {
                    if (s[i].getrollnumn() == rollnum)
                    {
                        s.RemoveAt(i);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in delete method.");
                Console.WriteLine(ex.Message);
            }
        }

        // This function is used for saving student data in text file
        public void writeToFile(Student student)
        {
            try
            {
                string fileName = "data.txt";
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

                // Save the student to in-memory list
                if (!s.Contains(student))
                    s.Add(student);

                // Overwrite the file with the entire list
                List<string> lines = new List<string>();
                foreach (var st in s)
                {
                    string strStudentData = "student: " + st.name + "," + st.age + "," + st.gmail + "," + st.subject + "," + st.rollnum;
                    lines.Add(strStudentData);
                }

                File.WriteAllLines(filePath, lines);

                Console.WriteLine("Student data written to file successfully .");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in writeToFile method.");
                Console.WriteLine(ex.Message);
            }
        }


        // This function is used for finding student by roll number
        public void Seacrh_Student_ById(int rollnum)
        {
            try
            {
                for (int i = 0; i < s.Count; i++)
                {
                    if (s[i].getrollnumn() == rollnum)
                    {
                        Console.WriteLine(s[i] + " FOUND");
                        return;
                    }
                }

                Console.WriteLine("Student with Roll Number " + rollnum + " not found.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in searchbyid method.");
                Console.WriteLine(ex.Message);
            }

        }

        // ✅ This function reads all students from file into memory and prints them
        public void readFromFile()
        {
            try
            {
                string fileName = "data.txt";
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

                if (!File.Exists(filePath))
                {
                    Console.WriteLine("No student data file found.");
                    return;
                }

                string[] lines = File.ReadAllLines(filePath);
                s.Clear(); // clear old list before loading

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    if (!line.StartsWith("student:")) continue;

                    string[] parts = line.Substring("student:".Length).Trim().Split(',');
                    if (parts.Length == 5)
                    {
                        string name = parts[0];
                        int age = int.Parse(parts[1]);
                        string gmail = parts[2];
                        string subject = parts[3];
                        string rollnum = parts[4];

                        Student student = new Student(name, age, gmail, subject, rollnum);
                        s.Add(student);

                        Console.WriteLine($"Loaded Student: {name}, Age: {age}, Email: {gmail}, Subject: {subject}, Roll No: {rollnum}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading student file: " + ex.Message);
            }
        }
    }
}
