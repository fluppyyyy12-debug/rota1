using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public TaskItem()
        {
            Date = DateTime.Today;
            Time = "9:00am";
            IsCompleted = false;
        }
    }
}