using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static TaskReady.TaskReady.Core.Variables;
using TaskReady.TaskReady.Core.Services;
using TaskReady.TaskReady.WinForms.Forms;

namespace TaskReady
{

    public partial class MainForm : Form
    {
        private TaskStorageService _storage = new TaskStorageService();
        private List<TaskItem> _tasks = new List<TaskItem>();
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadTasks();
        }
        private void LoadTasks()
        {
            _tasks = _storage.Load();
            dataGridTasksList.DataSource = null;
            dataGridTasksList.DataSource = _tasks;
        }
        private void searchBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            var form = new TaskAddOrEditForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                _storage.Add(form.CreatedTask);
                LoadTasks();
            }
        }

        private void filterBoxStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void filterBoxPriority_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void checkShowDone_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnEditTask_Click(object sender, EventArgs e)
        {

        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            if (dataGridTasksList.CurrentRow == null)
                return;

            var task = (TaskItem)dataGridTasksList.CurrentRow.DataBoundItem;

            _tasks.Remove(task);
            _storage.Save(_tasks);

            LoadTasks();
        }

        private void btnMarkDoneTask_Click(object sender, EventArgs e)
        {
            if (dataGridTasksList.CurrentRow == null)
                return;

            var task = (TaskItem)dataGridTasksList.CurrentRow.DataBoundItem;

            task.Status = "Выполнена";

            _storage.Save(_tasks);
            LoadTasks();
        }
        
        private void dataGridTasksList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
