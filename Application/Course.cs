using System;
using System.Collections.Generic;
using System.Linq;

namespace Application
{
    // Класс курса
    public abstract class Course
    {
        public Guid Id { get; }
        public string Name { get; private set; }
        public Teacher? Teacher { get; private set; }

        private readonly List<Student> _students = new List<Student>();
        public IReadOnlyCollection<Student> Students => _students.AsReadOnly();

        protected Course(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название курса не может быть пустым.", nameof(name));

            Id = Guid.NewGuid();
            Name = name;
        }

        public void AssignTeacher(Teacher teacher)
        {
            if (teacher == null)
                throw new ArgumentNullException(nameof(teacher));

            Teacher = teacher;
        }

        public void EnrollStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            if (_students.Any(s => s.Id == student.Id))
            {
                return;
            }

            _students.Add(student);
        }

        public void RemoveStudent(Guid studentId)
        {
            var student = _students.FirstOrDefault(s => s.Id == studentId);
            if (student != null)
            {
                _students.Remove(student);
            }
        }

        public string GetDescription()
        {
            var teacherName = Teacher?.FullName ?? "не назначен";
            return $"{Name} ({GetCourseTypeDescription()}), преподаватель: {teacherName}, кол-во студентов: {Students.Count}";
        }

        // Полиморфный метод – конкретный тип курса сам описывает свои особенности
        protected abstract string GetCourseTypeDescription();
    }
}
