using System;
using System.Collections.Generic;
using System.Linq;

namespace Application
{
    // Класс для менеджмента курсов
    public class CourseService
    {
        private readonly List<Course> _courses = new List<Course>();

        public IReadOnlyCollection<Course> GetAllCourses()
        {
            return _courses.AsReadOnly();
        }

        public void AddCourse(Course course)
        {
            if (course == null)
                throw new ArgumentNullException(nameof(course));

            if (_courses.Any(c => c.Id == course.Id))
                throw new InvalidOperationException("Курс с таким Id уже существует.");

            _courses.Add(course);
        }

        public bool RemoveCourse(Guid courseId)
        {
            var course = _courses.FirstOrDefault(c => c.Id == courseId);
            if (course == null)
                return false;

            _courses.Remove(course);
            return true;
        }

        public Course? GetCourse(Guid courseId)
        {
            return _courses.FirstOrDefault(c => c.Id == courseId);
        }

        public void AssignTeacher(Guid courseId, Teacher teacher)
        {
            if (teacher == null)
                throw new ArgumentNullException(nameof(teacher));

            var course = GetCourseOrThrow(courseId);
            course.AssignTeacher(teacher);
        }

        public void EnrollStudent(Guid courseId, Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            var course = GetCourseOrThrow(courseId);
            course.EnrollStudent(student);
        }

        public void RemoveStudent(Guid courseId, Guid studentId)
        {
            var course = GetCourseOrThrow(courseId);
            course.RemoveStudent(studentId);
        }

        public IReadOnlyCollection<Course> GetCoursesByTeacher(Guid teacherId)
        {
            var result = _courses
                .Where(c => c.Teacher != null && c.Teacher.Id == teacherId)
                .ToList();

            return result.AsReadOnly();
        }

        private Course GetCourseOrThrow(Guid courseId)
        {
            var course = GetCourse(courseId);
            if (course == null)
                throw new ArgumentException("Курс с указанным Id не найден.", nameof(courseId));

            return course;
        }
    }
}
