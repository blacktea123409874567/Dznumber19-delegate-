using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ДЗ__19
{
    public class Scheduler
    {
        private struct ScheduledTask
        {
            public Action Task;
            public string Name;

            public ScheduledTask(Action task, string name)
            {
                Task = task;
                Name = name;
            }
        }

        private List<ScheduledTask> tasks = new List<ScheduledTask>();

        public void ScheduleTask(Action task, string name)
        {
            tasks.Add(new ScheduledTask(task, name));
        }

        public void ExecuteAll()
        {
            foreach (var scheduledTask in tasks)
            {
                Console.WriteLine($"Выполнение задачи: {scheduledTask.Name}");
                scheduledTask.Task();
            }
        }
    }
}
