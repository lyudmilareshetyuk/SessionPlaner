using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SessionPlanner.Models
{
    public class TaskItem
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public TaskStatus Status { get; set; }

        public TaskItem(string title, string description, TaskStatus status)
        {
            Title = title;
            Description = description;
            CreatedDate = DateTime.Now;
            Status = status;
        }
    }

    // Enum для статусов задачи
    public enum TaskStatus
    {
        Planned,
        InProgress,
        Done
    }
}
