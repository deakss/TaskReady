using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static TaskReady.TaskReady.Core.Variables;

namespace TaskReady.TaskReady.WinForms.Forms
{
    public partial class TaskAddOrEditForm : Form
    {
        public TaskItem CreatedTask { get; private set; }
        public TaskAddOrEditForm()
        {
            InitializeComponent();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            CreatedTask = new TaskItem
            {
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                Category = cmbCategory.SelectedItem?.ToString(),
                Priority = int.Parse(cmbPriority.SelectedItem.ToString()),
                Deadline = dtpDeadline.Value,
                ReminderEnabled = chkReminder.Checked
            };

            DialogResult = DialogResult.OK;

            MessageBox.Show($"Название: {CreatedTask.Title}\nОписание: {CreatedTask.Description}");
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtTitle_TextChanged(object sender, EventArgs e)
        {

            label11.Text = "Название: " + txtTitle.Text;
        }

        private void chkReminder_CheckedChanged(object sender, EventArgs e)
        {
            label7.Text = "Напоминание " + (chkReminder.Checked ? "включено" : "выключено");
        }

        private void dtpDeadline_ValueChanged(object sender, EventArgs e)
        {
            label6.Text = "Дедлайн: " + dtpDeadline.Value.ToString("dd.MM.yyyy HH:mm");
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            label8.Text = "Категория: " + cmbCategory.SelectedItem?.ToString();
        }

        private void cmbPriority_SelectedIndexChanged(object sender, EventArgs e)
        {
            label9.Text = "Приоритет: " + cmbPriority.SelectedItem?.ToString();
        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {
            label10.Text= "Описание: " + txtDescription.Text;
        }
    }
}
