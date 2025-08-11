using SchoolManagementSystem_.Models;

namespace SchoolManagementSystem_.Interfaces
{
    // This interface is used for those classes which need to assign courses
    // Like Student and Teacher will use this interface
    public interface IAssignable
    {
        // This function is used for giving a course to student or teacher
        void AssignCourse(Course course);
    }
}
