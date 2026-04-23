using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskReady.TaskReady.Core
{
    public class Variables
    {
        public class TaskItem
        {
            public Guid TaskId { get; set; } = Guid.NewGuid();
            public string Title { get; set; }
            public string Description { get; set; }
            public string Category { get; set; }
            public int Priority { get; set; }
            public string Status { get; set; } = "Новая";
            public DateTime Deadline { get; set; }
            public bool ReminderEnabled { get; set; }
            public DateTime CreatedAt { get; set; } = DateTime.Now;
        }
    }
}
