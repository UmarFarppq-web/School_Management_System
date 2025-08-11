using SchoolManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.IO;

namespace SchoolManagementSystem_.Models
{
    internal class Teacher_Service
    {
        // This list is used for store all teachers
        List<Teacher> t = new List<Teacher>();

        // This function is use for add one teacher in list
        public void addteacher(Teacher teacher)
        {
            try
            {
                t.Add(teacher);
                WriteToFile_Teacher(teacher);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in addteacher method.");
                Console.WriteLine(ex.Message);
            }
        }

        // This function is use for get all teachers from list
        public List<Teacher> All_Teacher_Display()
        {
            try
            {
                return t;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in All_Teacher_Display method.");
                Console.WriteLine(ex.Message);
                return new List<Teacher>();
            }
        }

        // This function is use for update teacher using age
        public void Update_teacher(int age, Teacher updatedteacher)
        {
            try
            {
                for (int i = 0; i < t.Count; i++)
                {
                    if (t[i].getAge() == age)
                    {
                        t[i] = updatedteacher;
                    }
                }
                // After update, write new data in file
                WriteToFile_Teacher(updatedteacher);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in update method.");
                Console.WriteLine(ex.Message);
            }
        }

        // This function is use for delete teacher by age
        public void delete(string name)
        {
            try
            {
                for (int i = 0; i < t.Count; i++)
                {
                    if (t[i].getname() == name)
                    {
                        t.RemoveAt(i);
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

        // This function is use for write teacher data in text file
        public void WriteToFile_Teacher(Teacher teacher)
        {
            try
            {
                string fileName = "teacher_data.txt";
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

                // Save teacher to in-memory list
                if (!t.Contains(teacher))
                    t.Add(teacher);

                // Overwrite file with the entire list
                List<string> lines = new List<string>();
                foreach (var th in t)
                {
                    string strTeacherData = "teacher: " + th.name + "," + th.age + "," + th.gmail + "," + th.subject + "," + th.salary;
                    lines.Add(strTeacherData);
                }

                File.WriteAllLines(filePath, lines);

                Console.WriteLine("Teacher data written to file successfully .");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in writeToFile method.");
                Console.WriteLine(ex.Message);
            }
        }


        // This function is use for find teacher by age
        public void Searching_teacherByname(string name)
        {
            try
            {
                for (int i = 0; i < t.Count; i++)
                {
                    if (t[i].getname() == name)
                    {
                        Console.WriteLine(t[i] + " FOUND");
                        return;
                    }
                }

                Console.WriteLine("Teacher with Name " + name + " not found.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in Searching_teacherByname method.");
                Console.WriteLine(ex.Message);
            }
        }


        // ✅ This function reads all teachers from file into memory and prints them
        public void readFromFile()
        {
            try
            {
                string fileName = "teacher_data.txt";
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

                if (!File.Exists(filePath))
                {
                    Console.WriteLine("No teacher data file found.");
                    return;
                }

                string[] lines = File.ReadAllLines(filePath);
                t.Clear(); // clear old list before loading

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    if (!line.StartsWith("teacher:")) continue;

                    string[] parts = line.Substring("teacher:".Length).Trim().Split(',');
                    if (parts.Length == 5)
                    {
                        string name = parts[0];
                        int age = int.Parse(parts[1]);
                        string gmail = parts[2];
                        string subject = parts[3];
                        int salary = int.Parse(parts[4]);

                        Teacher teacher = new Teacher(name, age, gmail, subject, salary);
                        t.Add(teacher);

                        Console.WriteLine($"Loaded Teacher: {name}, Age: {age}, Email: {gmail}, Subject: {subject}, Salary: {salary}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading teacher file: " + ex.Message);
            }
        }
    }
}
