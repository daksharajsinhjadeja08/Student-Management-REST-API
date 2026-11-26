
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Services
{
    public class StudentService
    {
        private readonly List<Student> students = new List<Student>();

        public List<Student> GetAllStudents()
        {
            return students;
        }

        public Student? GetStudentById(int id)
        {
            return students.FirstOrDefault(s => s.Id == id);
        }

        public void AddStudent(Student student)
        {
            students.Add(student);
        }

        public bool UpdateStudent(int id, Student updatedStudent)
        {
            var student = GetStudentById(id);

            if (student == null)
                return false;

            student.Name = updatedStudent.Name;
            student.Age = updatedStudent.Age;
            student.Email = updatedStudent.Email;
            student.Course = updatedStudent.Course;

            return true;
        }

        public bool DeleteStudent(int id)
        {
            var student = GetStudentById(id);

            if (student == null)
                return false;

            students.Remove(student);
            return true;
        }
    }
}
