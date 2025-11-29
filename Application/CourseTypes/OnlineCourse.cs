using System;

namespace Application
{
    // Класс онлайн курса
    public class OnlineCourse : Course
    {
        public string Platform { get; private set; }
        public string Url { get; private set; }

        public OnlineCourse(string name, string platform, string url)
            : base(name)
        {
            if (string.IsNullOrWhiteSpace(platform))
                throw new ArgumentException("Платформа не может быть пустой.", nameof(platform));

            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("Ссылка не может быть пустой.", nameof(url));

            Platform = platform;
            Url = url;
        }

        protected override string GetCourseTypeDescription()
        {
            return $"онлайн, платформа: {Platform}, ссылка: {Url}";
        }
    }
}
