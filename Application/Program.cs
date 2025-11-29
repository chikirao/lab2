using System;
using System.Collections.Generic;
using System.Linq;

namespace Application
{
    // Класс консольной программы
    internal class Program
    {
        private static readonly CourseService _courseService = new CourseService();
        private static readonly List<Teacher> _teachers = new List<Teacher>();
        private static readonly List<Student> _students = new List<Student>();

        private static void Main(string[] args)
        {
            bool exit = false;
            while (!exit)
            {
                ShowMenu();
                Console.Write("Выберите пункт меню: ");
                var input = Console.ReadLine();
                Console.WriteLine();

                switch (input)
                {
                    case "1":
                        AddTeacher();
                        break;
                    case "2":
                        AddStudent();
                        break;
                    case "3":
                        AddCourse();
                        break;
                    case "4":
                        RemoveCourse();
                        break;
                    case "5":
                        AssignTeacherToCourse();
                        break;
                    case "6":
                        EnrollStudentToCourse();
                        break;
                    case "7":
                        ShowCoursesByTeacher();
                        break;
                    case "8":
                        ShowAllCoursesWithStudents();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Неизвестный пункт меню.");
                        break;
                }

                Console.WriteLine();
            }
        }

        private static void ShowMenu()
        {
            Console.WriteLine("===== Система управления курсами и преподавателями =====");
            Console.WriteLine("1. Добавить преподавателя");
            Console.WriteLine("2. Добавить студента");
            Console.WriteLine("3. Добавить курс");
            Console.WriteLine("4. Удалить курс");
            Console.WriteLine("5. Назначить преподавателя на курс");
            Console.WriteLine("6. Записать студента на курс");
            Console.WriteLine("7. Показать курсы, которые ведет преподаватель");
            Console.WriteLine("8. Показать все курсы со студентами");
            Console.WriteLine("0. Выход");
            Console.WriteLine("========================================================");
        }

        private static void AddTeacher()
        {
            Console.Write("Введите ФИО преподавателя: ");
            var name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("ФИО не может быть пустым.");
                return;
            }

            var teacher = new Teacher(name);
            _teachers.Add(teacher);

            Console.WriteLine($"Преподаватель добавлен. Id: {teacher.Id}");
        }

        private static void AddStudent()
        {
            Console.Write("Введите ФИО студента: ");
            var name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("ФИО не может быть пустым.");
                return;
            }

            var student = new Student(name);
            _students.Add(student);

            Console.WriteLine($"Студент добавлен. Id: {student.Id}");
        }

        private static void AddCourse()
        {
            Console.Write("Введите название курса: ");
            var name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Название курса не может быть пустым.");
                return;
            }

            Console.WriteLine("Выберите тип курса: 1 – онлайн, 2 – офлайн");
            var typeInput = Console.ReadLine();

            Course course;
            if (typeInput == "1")
            {
                Console.Write("Введите название платформы: ");
                var platform = Console.ReadLine();

                Console.Write("Введите ссылку на курс: ");
                var url = Console.ReadLine();

                try
                {
                    course = new OnlineCourse(name, platform ?? string.Empty, url ?? string.Empty);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                    return;
                }
            }
            else if (typeInput == "2")
            {
                Console.Write("Введите корпус: ");
                var building = Console.ReadLine();

                Console.Write("Введите аудиторию: ");
                var classroom = Console.ReadLine();

                try
                {
                    course = new OfflineCourse(name, building ?? string.Empty, classroom ?? string.Empty);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Неизвестный тип курса.");
                return;
            }

            _courseService.AddCourse(course);
            Console.WriteLine($"Курс добавлен. Id: {course.Id}");
        }

        private static void RemoveCourse()
        {
            var course = SelectCourse();
            if (course == null)
                return;

            bool removed = _courseService.RemoveCourse(course.Id);
            Console.WriteLine(removed ? "Курс удален." : "Курс не найден.");
        }

        private static void AssignTeacherToCourse()
        {
            var course = SelectCourse();
            if (course == null)
                return;

            var teacher = SelectTeacher();
            if (teacher == null)
                return;

            _courseService.AssignTeacher(course.Id, teacher);
            Console.WriteLine("Преподаватель назначен на курс.");
        }

        private static void EnrollStudentToCourse()
        {
            var course = SelectCourse();
            if (course == null)
                return;

            var student = SelectStudent();
            if (student == null)
                return;

            _courseService.EnrollStudent(course.Id, student);
            Console.WriteLine("Студент записан на курс.");
        }

        private static void ShowCoursesByTeacher()
        {
            var teacher = SelectTeacher();
            if (teacher == null)
                return;

            var courses = _courseService.GetCoursesByTeacher(teacher.Id);

            if (!courses.Any())
            {
                Console.WriteLine("Данный преподаватель не ведет курсы.");
                return;
            }

            Console.WriteLine($"Курсы, которые ведет {teacher.FullName}:");
            foreach (var course in courses)
            {
                Console.WriteLine($"- {course.GetDescription()} (Id: {course.Id})");
            }
        }

        private static void ShowAllCoursesWithStudents()
        {
            var courses = _courseService.GetAllCourses();
            if (!courses.Any())
            {
                Console.WriteLine("Курсы еще не созданы.");
                return;
            }

            foreach (var course in courses)
            {
                Console.WriteLine($"Курс: {course.GetDescription()}");
                if (!course.Students.Any())
                {
                    Console.WriteLine("  Студенты: пока никто не записан.");
                }
                else
                {
                    Console.WriteLine("  Студенты:");
                    foreach (var student in course.Students)
                    {
                        Console.WriteLine($"    - {student.FullName} (Id: {student.Id})");
                    }
                }

                Console.WriteLine();
            }
        }

        private static Course? SelectCourse()
        {
            var courses = _courseService.GetAllCourses().ToList();
            if (!courses.Any())
            {
                Console.WriteLine("Курсы отсутствуют. Сначала создайте курс.");
                return null;
            }

            Console.WriteLine("Список курсов:");
            for (int i = 0; i < courses.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {courses[i].GetDescription()} (Id: {courses[i].Id})");
            }

            Console.Write("Выберите номер курса: ");
            var input = Console.ReadLine();

            if (!int.TryParse(input, out int index) || index < 1 || index > courses.Count)
            {
                Console.WriteLine("Некорректный номер курса.");
                return null;
            }

            return courses[index - 1];
        }

        private static Teacher? SelectTeacher()
        {
            if (!_teachers.Any())
            {
                Console.WriteLine("Преподаватели отсутствуют. Сначала добавьте преподавателя.");
                return null;
            }

            Console.WriteLine("Список преподавателей:");
            for (int i = 0; i < _teachers.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_teachers[i]}");
            }

            Console.Write("Выберите номер преподавателя: ");
            var input = Console.ReadLine();

            if (!int.TryParse(input, out int index) || index < 1 || index > _teachers.Count)
            {
                Console.WriteLine("Некорректный номер преподавателя.");
                return null;
            }

            return _teachers[index - 1];
        }

        private static Student? SelectStudent()
        {
            if (!_students.Any())
            {
                Console.WriteLine("Студенты отсутствуют. Сначала добавьте студента.");
                return null;
            }

            Console.WriteLine("Список студентов:");
            for (int i = 0; i < _students.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_students[i]}");
            }

            Console.Write("Выберите номер студента: ");
            var input = Console.ReadLine();

            if (!int.TryParse(input, out int index) || index < 1 || index > _students.Count)
            {
                Console.WriteLine("Некорректный номер студента.");
                return null;
            }

            return _students[index - 1];
        }
    }
}
