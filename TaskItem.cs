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
            Date = DateTime.Today;
            Time = "9:00am";
            IsCompleted = false;
            CompletedDate = null;
        }
    }
}