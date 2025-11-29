using System;
using System.Linq;
using Xunit;

namespace Application.Tests
{
    public class CourseServiceTests
    {
        [Fact]
        public void AddCourse_ShouldStoreCourse()
        {
            // Arrange
            var service = new CourseService();
            var course = new OnlineCourse("OOP", "Stepik", "https://stepik.org/oop");

            // Act
            service.AddCourse(course);
            var allCourses = service.GetAllCourses();

            // Assert
            Assert.Contains(course, allCourses);
        }

        [Fact]
        public void RemoveCourse_ShouldRemoveCourseAndReturnTrue()
        {
            // Arrange
            var service = new CourseService();
            var course = new OfflineCourse("Алгосы", "Кронва", "666");
            service.AddCourse(course);

            // Act
            bool removed = service.RemoveCourse(course.Id);
            var allCourses = service.GetAllCourses();

            // Assert
            Assert.True(removed);
            Assert.DoesNotContain(course, allCourses);
        }

        [Fact]
        public void AssignTeacher_ShouldAssignTeacherToCourse()
        {
            // Arrange
            var service = new CourseService();
            var course = new OnlineCourse("C#", "backboost", "https://backboost.courses.itmo.ru");
            var teacher = new Teacher("Слюсаренко Сергей Владимирович");
            service.AddCourse(course);

            // Act
            service.AssignTeacher(course.Id, teacher);
            var updatedCourse = service.GetCourse(course.Id);

            // Assert
            Assert.NotNull(updatedCourse);
            Assert.NotNull(updatedCourse!.Teacher);
            Assert.Equal(teacher.Id, updatedCourse.Teacher!.Id);
        }

        [Fact]
        public void EnrollStudent_ShouldAddStudentToCourse()
        {
            // Arrange
            var service = new CourseService();
            var course = new OfflineCourse("БД", "Ломо", "1");
            var student = new Student("Конанчук Иван Алексеевич");
            service.AddCourse(course);

            // Act
            service.EnrollStudent(course.Id, student);

            var updatedCourse = service.GetCourse(course.Id);

            // Assert
            Assert.NotNull(updatedCourse);
            Assert.Single(updatedCourse!.Students);
            Assert.Equal(student.Id, updatedCourse.Students.First().Id);
        }

        [Fact]
        public void EnrollStudent_Twice_ShouldNotDuplicateStudent()
        {
            // Arrange
            var service = new CourseService();
            var course = new OnlineCourse("Сигма", "Sigma", "https://sigma.com");
            var student = new Student("Сидоров Сигма Сидорович");
            service.AddCourse(course);

            // Act
            service.EnrollStudent(course.Id, student);
            service.EnrollStudent(course.Id, student); // вторая попытка

            var updatedCourse = service.GetCourse(course.Id);

            // Assert
            Assert.NotNull(updatedCourse);
            Assert.Single(updatedCourse!.Students); // студент один раз
        }

        [Fact]
        public void GetCoursesByTeacher_ShouldReturnOnlyTeachersCourses()
        {
            // Arrange
            var service = new CourseService();

            var teacher1 = new Teacher("Преподаватель 1");
            var teacher2 = new Teacher("Преподаватель 2");

            var course1 = new OnlineCourse("OOP", "Stepik", "https://stepik.org/oop");
            var course2 = new OfflineCourse("Math", "Кронва", "201");
            var course3 = new OnlineCourse("OS", "Coursera", "https://coursera.org/os");

            service.AddCourse(course1);
            service.AddCourse(course2);
            service.AddCourse(course3);

            service.AssignTeacher(course1.Id, teacher1);
            service.AssignTeacher(course2.Id, teacher1);
            service.AssignTeacher(course3.Id, teacher2);

            // Act
            var teacher1Courses = service.GetCoursesByTeacher(teacher1.Id);
            var teacher2Courses = service.GetCoursesByTeacher(teacher2.Id);

            // Assert
            Assert.Equal(2, teacher1Courses.Count);
            Assert.Contains(course1, teacher1Courses);
            Assert.Contains(course2, teacher1Courses);

            Assert.Single(teacher2Courses);
            Assert.Contains(course3, teacher2Courses);
        }
    }
}
