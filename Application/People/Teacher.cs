using System;

namespace Application
{
    // Класс преподавателя
    public class Teacher
    {
        public Guid Id { get; }
        public string FullName { get; }

        public Teacher(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("ФИО не может быть пустым.", nameof(fullName));

            Id = Guid.NewGuid();
            FullName = fullName;
        }

        public override string ToString()
        {
            return $"{FullName} (Id: {Id})";
        }
    }
}
