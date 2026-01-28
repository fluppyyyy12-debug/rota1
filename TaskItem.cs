using System;

namespace rota
{
    public class TaskItem
    {
        public string Title { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public string Time { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedDate { get; set; } // Дата выполнения

        public TaskItem()
        {
            Title = "Новая задача";
            Category = "Дом";
            Description = "";
            Date = DateTime.Today;
            Time = "18:00";
            IsCompleted = false;
            CompletedDate = null;
        }

        // Удобное свойство для отображения даты и времени вместе
        public DateTime FullDateTime
        {
            get
            {
                try
                {
                    // Парсим время из строки
                    var timeParts = Time.Split(':');
                    if (timeParts.Length >= 2 &&
                        int.TryParse(timeParts[0], out int hours) &&
                        int.TryParse(timeParts[1], out int minutes))
                    {
                        return Date.Date.AddHours(hours).AddMinutes(minutes);
                    }
                }
                catch
                {
                    // Если не удалось распарсить, возвращаем только дату
                }
                return Date.Date;
            }
        }

        // Метод для преобразования в строку
        public override string ToString()
        {
            return $"{Title} ({Category}) - {Date:dd.MM.yyyy} {Time}";
        }
    }
}