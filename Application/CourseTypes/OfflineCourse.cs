using System;

namespace Application
{
    // Класс офлайн курса
    public class OfflineCourse : Course
    {
        public string Building { get; private set; }
        public string Classroom { get; private set; }

        public OfflineCourse(string name, string building, string classroom)
            : base(name)
        {
            if (string.IsNullOrWhiteSpace(building))
                throw new ArgumentException("Корпус не может быть пустым.", nameof(building));

            if (string.IsNullOrWhiteSpace(classroom))
                throw new ArgumentException("Аудитория не может быть пустой.", nameof(classroom));

            Building = building;
            Classroom = classroom;
        }

        protected override string GetCourseTypeDescription()
        {
            return $"офлайн, корпус: {Building}, аудитория: {Classroom}";
        }
    }
}
