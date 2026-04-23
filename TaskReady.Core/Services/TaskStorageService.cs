using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Newtonsoft.Json;
using System.Threading.Tasks;
using static TaskReady.TaskReady.Core.Variables;

namespace TaskReady.TaskReady.Core.Services
{
    public class TaskStorageService
    {
        private readonly string _filePath =
    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\data\tasks.json");

        public List<TaskItem> Load()
        {
            if (!File.Exists(_filePath))
                return new List<TaskItem>();

            var json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<TaskItem>();

            try
            {
                return JsonConvert.DeserializeObject<List<TaskItem>>(json)
                       ?? new List<TaskItem>();
            }
            catch
            {
                // если файл сломан — обнуляем
                return new List<TaskItem>();
            }
        }

        public void Save(List<TaskItem> tasks)
        {
            var directory = Path.GetDirectoryName(_filePath);

            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            var json = System.Text.Json.JsonSerializer.Serialize(tasks, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);
        }

        public void Add(TaskItem task)
        {
            var tasks = Load();
            tasks.Add(task);
            Save(tasks);
        }
    }
}
