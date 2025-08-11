// Importing namespace where Student, Teacher, Course, and Department classes are stored (OOP: Namespacing)
using SchoolManagementSystem_.Models;

// Importing basic C# functionalities like Console input/output, Exception handling
using System;

namespace SchoolManagementSystem_.MAIN // Defining a namespace to logically group related classes (OOP: Namespacing)
{
    internal class Program // Defining the Program class (OOP: Class definition)
    {
        static void Main(string[] args) // Main method → Entry point of the application (Method declaration)
        {
            try // Start of try block (Exception Handling: Used to catch runtime errors)
            {
                // ===================== OBJECT CREATION =====================
                // Creating service object for managing students (OOP: Object instantiation)
                Student_Service studentService = new Student_Service();

                // Creating service object for managing teachers
                Teacher_Service teacherService = new Teacher_Service();

                // Creating a department object with some initial values
                Department department = new Department("", "", "", 1, "Computer Science");

                // ===================== ADDING TEACHERS =====================
                // Creating Teacher object using parameterized constructor
                Teacher teacher1 = new Teacher("ISMAIL", 35, "ismail@gmail.com", "C#", 50000);
                Teacher teacher2 = new Teacher("HASEEB", 35, "haseeb@gmail.com", "PROGRAMMING", 45000);

                // Adding teacher objects to teacher service (Method call)
                teacherService.addteacher(teacher1);
                teacherService.addteacher(teacher2);

                // ===================== ADDING STUDENTS =====================
                // Creating Student objects
                Student student1 = new Student("UMAR", 25, "umar@gmail.com", "OOP", "A", 1);
                Student student2 = new Student("AZAN", 10, "azan@gmail.com", "URDU", "B", 2);

                // Adding student objects to student service
                studentService.Adding_student(student2);
                studentService.Adding_student(student1);

                // ===================== ADDING COURSES =====================
                // Creating Course objects
                Course course1 = new Course("Object Oriented Programming", "CS101", "3");
                Course course2 = new Course("Data Structures", "CS102", "3");

                // Adding course objects to department
                department.addcourse(course1);
                department.addcourse(course2);

                // Variable to store user input for main menu loop
                string mainChoice;

                // ===================== MAIN MENU LOOP =====================
                do // Loop ensures menu is displayed at least once (Looping: do-while)
                {
                    // Displaying the main menu (Console output)
                    Console.WriteLine("\n========== MAIN MENU ==========");
                    Console.WriteLine("1 : MANAGE STUDENTS");
                    Console.WriteLine("2 : MANAGE TEACHERS");
                    Console.WriteLine("3 : MANAGE COURSES");
                    Console.WriteLine("4 : EXIT...");
                    Console.Write("ENTER YOUR CHOICE: ");

                    // Taking user input and converting it to integer (Type conversion)
                    int choice = int.Parse(Console.ReadLine());

                    // Switch statement to execute menu choice (Conditional logic)
                    switch (choice)
                    {
                        // ================= STUDENT MENU =================
                        case 1:
                            string studentMenuChoice; // Stores user's choice for student menu loop
                            do
                            {
                                // Displaying student management menu
                                Console.WriteLine("\n--- STUDENT MENU ---");
                                Console.WriteLine("1 : ADD STUDENTS");
                                Console.WriteLine("2 : DISPLAY ALL STUDENTS");
                                Console.WriteLine("3 : SEARCH STUDENT BY ID");
                                Console.WriteLine("4 : UPDATE STUDENT BY ID");
                                Console.WriteLine("5 : DELETE STUDENT BY ID");
                                Console.WriteLine("6 : WRITE DATA TO FILE");
                                Console.WriteLine("7 : READ DATA FROM FILE");
                                Console.Write("ENTER YOUR CHOICE: ");

                                // Taking student menu choice
                                int studentChoice = int.Parse(Console.ReadLine());

                                // Switch for student menu
                                switch (studentChoice)
                                {
                                    // Add student
                                    case 1:
                                        string addMoreStudents; // Controls loop for adding multiple students
                                        do
                                        {
                                            // Taking student details from user
                                            Console.Write("ENTER NAME: ");
                                            string name = Console.ReadLine();
                                            Console.Write("ENTER AGE: ");
                                            int age = int.Parse(Console.ReadLine());
                                            Console.Write("ENTER EMAIL: ");
                                            string email = Console.ReadLine();
                                            Console.Write("ENTER SUBJECT: ");
                                            string subject = Console.ReadLine();
                                            Console.Write("ENTER GRADE: ");
                                            string grade = Console.ReadLine();
                                            Console.Write("ENTER ROLL NUMBER: ");
                                            int rollNumber = int.Parse(Console.ReadLine());

                                            // Creating Student object
                                            Student student = new Student(name, age, email, subject, grade, rollNumber);

                                            // Adding student to service
                                            studentService.Adding_student(student);

                                            // Asking user if they want to add another
                                            Console.Write("STUDENT ADDED SUCCESSFULLY. ADD ANOTHER? (y/n): ");
                                            addMoreStudents = Console.ReadLine();

                                        } while (addMoreStudents.ToLower() == "y"); // Repeat if user types 'y'
                                        break;

                                    // Display all students
                                    case 2:
                                        List<Student> allStudents = studentService.All_Student_Display(); // Get all students
                                        for (int i = 0; i < allStudents.Count; i++) // Loop through list
                                        {
                                            Person person = allStudents[i]; // Polymorphism: Treat Student as Person
                                            person.displayinfo(); // Call overridden method
                                        }
                                        break;

                                    // Search student
                                    case 3:
                                        Console.Write("ENTER THE ROLL NUMBER TO SEARCH: ");
                                        int searchRoll = int.Parse(Console.ReadLine());
                                        studentService.Seacrh_Student_ById(searchRoll); // Search method call
                                        break;

                                    // Update student
                                    case 4:
                                        Console.Write("ENTER THE ROLL NUMBER TO UPDATE: ");
                                        int rollToUpdate = int.Parse(Console.ReadLine());
                                        Console.Write("ENTER UPDATED NAME: ");
                                        string updatedName = Console.ReadLine();
                                        Console.Write("ENTER UPDATED AGE: ");
                                        int updatedAge = int.Parse(Console.ReadLine());
                                        Console.Write("ENTER UPDATED EMAIL: ");
                                        string updatedEmail = Console.ReadLine();
                                        Console.Write("ENTER UPDATED SUBJECT: ");
                                        string updatedSubject = Console.ReadLine();
                                        Console.Write("ENTER UPDATED GRADE: ");
                                        string updatedGrade = Console.ReadLine();
                                        Console.Write("ENTER UPDATED ROLL NUMBER: ");
                                        int updatedRollNo = int.Parse(Console.ReadLine());

                                        // Create updated student object
                                        Student updatedStudent = new Student(updatedName, updatedAge, updatedEmail, updatedSubject, updatedGrade, updatedRollNo);

                                        // Update student in service
                                        studentService.Updating_Student_Id(rollToUpdate, updatedStudent);
                                        break;

                                    // Delete student
                                    case 5:
                                        Console.Write("ENTER THE ROLL NUMBER TO DELETE: ");
                                        int rollToDelete = int.Parse(Console.ReadLine());
                                        studentService.Deleting_Student(rollToDelete);
                                        break;

                                    // Write students to file
                                    case 6:
                                        List<Student> allStudentsForFile = studentService.All_Student_Display();
                                        for (int i = 0; i < allStudentsForFile.Count; i++)
                                        {
                                            studentService.writeToFile(allStudentsForFile[i]);
                                        }
                                        break;

                                    // Read students from file
                                    case 7:
                                        studentService.readFromFile();
                                        break;
                                }

                                // Ask if user wants to stay in student menu
                                Console.Write("STAY IN STUDENT MENU? (y/n): ");
                                studentMenuChoice = Console.ReadLine();

                            } while (studentMenuChoice == "y"); // Repeat student menu if 'y'
                            break;

                        // ================= TEACHER MENU =================
                        case 2:
                            string teacherMenuChoice;
                            do
                            {
                                // Displaying teacher menu
                                Console.WriteLine("\n--- TEACHER MENU ---");
                                Console.WriteLine("1 : ADD TEACHER");
                                Console.WriteLine("2 : DISPLAY ALL TEACHERS");
                                Console.WriteLine("3 : SEARCH TEACHER BY NAME");
                                Console.WriteLine("4 : UPDATE TEACHER BY NAME");
                                Console.WriteLine("5 : DELETE TEACHER BY NAME");
                                Console.WriteLine("6 : SAVE TEACHER DATA TO FILE");
                                Console.WriteLine("7 : READ TEACHER DATA FROM FILE");
                                Console.Write("ENTER YOUR CHOICE: ");

                                int teacherChoice = int.Parse(Console.ReadLine());

                                switch (teacherChoice)
                                {
                                    // Add teacher
                                    case 1:
                                        string addMoreTeachers;
                                        do
                                        {
                                            Console.Write("ENTER NAME: ");
                                            string nameT = Console.ReadLine();
                                            Console.Write("ENTER AGE: ");
                                            int age = int.Parse(Console.ReadLine());
                                            Console.Write("ENTER EMAIL: ");
                                            string email = Console.ReadLine();
                                            Console.Write("ENTER SUBJECT: ");
                                            string subject = Console.ReadLine();
                                            Console.Write("ENTER SALARY: ");
                                            int salary = int.Parse(Console.ReadLine());

                                            Teacher teacher = new Teacher(nameT, age, email, subject, salary);
                                            teacherService.addteacher(teacher);

                                            Console.Write("TEACHER ADDED SUCCESSFULLY. ADD ANOTHER? (y/n): ");
                                            addMoreTeachers = Console.ReadLine();
                                        } while (addMoreTeachers.ToLower() == "y");
                                        break;

                                    // Display all teachers
                                    case 2:
                                        List<Teacher> allTeachers = teacherService.All_Teacher_Display();
                                        for (int i = 0; i < allTeachers.Count; i++)
                                        {
                                            Person person = allTeachers[i];
                                            person.displayinfo();
                                        }
                                        break;

                                    // Search teacher
                                    case 3:
                                        Console.Write("ENTER THE Name OF TEACHER TO SEARCH: ");
                                        string name = Console.ReadLine();
                                        teacherService.Searching_teacherByname(name);
                                        break;

                                    // Update teacher
                                    case 4:
                                        Console.Write("ENTER THE AGE OF TEACHER TO UPDATE: ");
                                        int teacherIdToUpdate = int.Parse(Console.ReadLine());
                                        Console.Write("ENTER UPDATED NAME: ");
                                        string updatedTeacherName = Console.ReadLine();
                                        Console.Write("ENTER UPDATED AGE: ");
                                        int updatedTeacherAge = int.Parse(Console.ReadLine());
                                        Console.Write("ENTER UPDATED EMAIL: ");
                                        string updatedTeacherEmail = Console.ReadLine();
                                        Console.Write("ENTER UPDATED SUBJECT: ");
                                        string updatedTeacherSubject = Console.ReadLine();
                                        Console.Write("ENTER UPDATED SALARY: ");
                                        int updatedTeacherSalary = int.Parse(Console.ReadLine());

                                        Teacher updatedTeacher = new Teacher(updatedTeacherName, updatedTeacherAge, updatedTeacherEmail, updatedTeacherSubject, updatedTeacherSalary);
                                        teacherService.Update_teacher(teacherIdToUpdate, updatedTeacher);
                                        break;

                                    // Delete teacher
                                    case 5:
                                        Console.Write("ENTER THE Name OF TEACHER TO DELETE: ");
                                        name = Console.ReadLine();
                                        teacherService.delete(name);
                                        break;

                                    // Write teacher to file
                                    case 6:
                                        List<Teacher> teachersForFile = teacherService.All_Teacher_Display();
                                        for (int i = 0; i < teachersForFile.Count; i++)
                                        {
                                            teacherService.WriteToFile_Teacher(teachersForFile[i]);
                                        }
                                        break;

                                    // Read teacher from file
                                    case 7:
                                        teacherService.readFromFile();
                                        break;
                                }

                                Console.Write("STAY IN TEACHER MENU? (y/n): ");
                                teacherMenuChoice = Console.ReadLine();

                            } while (teacherMenuChoice == "y");
                            break;

                        // ================= COURSE MENU =================
                        case 3:
                            string courseMenuChoice;
                            do
                            {
                                // Display course menu
                                Console.WriteLine("\n--- COURSE MENU ---");
                                Console.WriteLine("1 : ADD COURSE");
                                Console.WriteLine("2 : DISPLAY ALL COURSES");
                                Console.WriteLine("3 : SEARCH COURSE BY ID");
                                Console.WriteLine("4 : UPDATE COURSE BY ID");
                                Console.WriteLine("5 : DELETE COURSE BY ID");
                                Console.WriteLine("6 : ASSIGN COURSE TO STUDENT");
                                Console.WriteLine("7 : ASSIGN COURSE TO TEACHER");
                                Console.WriteLine("8 : WRITE COURSES TO FILE");
                                Console.WriteLine("9 : READ COURSES FROM FILE");
                                Console.Write("ENTER YOUR CHOICE: ");

                                int courseChoice = int.Parse(Console.ReadLine());

                                switch (courseChoice)
                                {
                                    // Add course
                                    case 1:
                                        string addMoreCourses;
                                        do
                                        {
                                            Console.Write("ENTER COURSE NAME: ");
                                            string courseName = Console.ReadLine();
                                            Console.Write("ENTER COURSE ID: ");
                                            string courseId = Console.ReadLine();
                                            Console.Write("ENTER CREDITS: ");
                                            string credits = Console.ReadLine();

                                            Course newCourse = new Course(courseName, courseId, credits);
                                            department.addcourse(newCourse);

                                            Console.Write("COURSE ADDED SUCCESSFULLY. ADD ANOTHER? (y/n): ");
                                            addMoreCourses = Console.ReadLine();
                                        } while (addMoreCourses.ToLower() == "y");
                                        break;

                                    // Display all courses
                                    case 2:
                                        department.getalldata();
                                        break;

                                    // Search course
                                    case 3:
                                        Console.Write("ENTER COURSE ID TO SEARCH: ");
                                        string searchCourseId = Console.ReadLine();
                                        department.search_Course_By_ID(searchCourseId);
                                        break;

                                    // Update course
                                    case 4:
                                        Console.Write("ENTER COURSE ID TO UPDATE: ");
                                        string updateCourseId = Console.ReadLine();
                                        Console.Write("ENTER UPDATED COURSE NAME: ");
                                        string newCourseName = Console.ReadLine();
                                        Console.Write("ENTER UPDATED CREDITS: ");
                                        string newCredits = Console.ReadLine();
                                        Course updatedCourse = new Course(newCourseName, updateCourseId, newCredits);
                                        department.updatecoures(updateCourseId, updatedCourse);
                                        break;

                                    // Delete course
                                    case 5:
                                        Console.Write("ENTER COURSE ID TO DELETE: ");
                                        string deleteCourseId = Console.ReadLine();
                                        department.deletecourse(deleteCourseId);
                                        break;

                                    // Assign course to student
                                    case 6:
                                        department.AssignCourseToStudent(student1, course2);
                                        break;

                                    // Assign course to teacher
                                    case 7:
                                        department.AssignCourseToTeacher(teacher1, course2);
                                        break;

                                    // Write courses to file
                                    case 8:
                                        department.WriteToFile_CourseData();
                                        break;

                                    // Read courses from file
                                    case 9:
                                        department.ReadFromFile_CourseData();
                                        break;
                                }

                                Console.Write("STAY IN COURSE MENU? (y/n): ");
                                courseMenuChoice = Console.ReadLine();

                            } while (courseMenuChoice == "y");
                            break;

                        // Exit program
                        case 4:
                            Console.WriteLine("EXITING PROGRAM...");
                            return;
                    }

                    Console.Write("\nSTAY IN MAIN MENU? (y/n): ");
                    mainChoice = Console.ReadLine();

                } while (mainChoice == "y"); // Repeat main menu

                Console.WriteLine("EXIT....."); 
            }
            catch (Exception ex) // Catch block to handle any runtime errors
            {
                Console.WriteLine("IN EXCEPTION CTA");
                Console.WriteLine(ex.ToString()); 
            }
        }
    }
}
