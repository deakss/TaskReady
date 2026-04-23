namespace TaskReady
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabTasks = new System.Windows.Forms.TabPage();
            this.tabCalendar = new System.Windows.Forms.TabPage();
            this.tabStats = new System.Windows.Forms.TabPage();
            this.dataGridTasksList = new System.Windows.Forms.DataGridView();
            this.searchBox = new System.Windows.Forms.TextBox();
            this.filterBoxStatus = new System.Windows.Forms.ComboBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.btnAddTask = new System.Windows.Forms.Button();
            this.filterBoxPriority = new System.Windows.Forms.ComboBox();
            this.btnEditTask = new System.Windows.Forms.Button();
            this.btnDeleteTask = new System.Windows.Forms.Button();
            this.btnMarkDoneTask = new System.Windows.Forms.Button();
            this.filterBoxCategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabTasks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridTasksList)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabTasks);
            this.tabControl1.Controls.Add(this.tabCalendar);
            this.tabControl1.Controls.Add(this.tabStats);
            this.tabControl1.ItemSize = new System.Drawing.Size(300, 30);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.Padding = new System.Drawing.Point(10, 3);
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(726, 785);
            this.tabControl1.TabIndex = 0;
            // 
            // tabTasks
            // 
            this.tabTasks.Controls.Add(this.label5);
            this.tabTasks.Controls.Add(this.label4);
            this.tabTasks.Controls.Add(this.label3);
            this.tabTasks.Controls.Add(this.label2);
            this.tabTasks.Controls.Add(this.label1);
            this.tabTasks.Controls.Add(this.filterBoxCategory);
            this.tabTasks.Controls.Add(this.btnMarkDoneTask);
            this.tabTasks.Controls.Add(this.btnDeleteTask);
            this.tabTasks.Controls.Add(this.btnEditTask);
            this.tabTasks.Controls.Add(this.filterBoxPriority);
            this.tabTasks.Controls.Add(this.btnAddTask);
            this.tabTasks.Controls.Add(this.dateTimePicker1);
            this.tabTasks.Controls.Add(this.filterBoxStatus);
            this.tabTasks.Controls.Add(this.searchBox);
            this.tabTasks.Controls.Add(this.dataGridTasksList);
            this.tabTasks.Location = new System.Drawing.Point(4, 34);
            this.tabTasks.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabTasks.Name = "tabTasks";
            this.tabTasks.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabTasks.Size = new System.Drawing.Size(718, 747);
            this.tabTasks.TabIndex = 0;
            this.tabTasks.Text = "Задачи";
            this.tabTasks.UseVisualStyleBackColor = true;
            // 
            // tabCalendar
            // 
            this.tabCalendar.Location = new System.Drawing.Point(4, 34);
            this.tabCalendar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabCalendar.Name = "tabCalendar";
            this.tabCalendar.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabCalendar.Size = new System.Drawing.Size(713, 747);
            this.tabCalendar.TabIndex = 1;
            this.tabCalendar.Text = "Календарь";
            this.tabCalendar.UseVisualStyleBackColor = true;
            // 
            // tabStats
            // 
            this.tabStats.Location = new System.Drawing.Point(4, 34);
            this.tabStats.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabStats.Name = "tabStats";
            this.tabStats.Size = new System.Drawing.Size(713, 747);
            this.tabStats.TabIndex = 2;
            this.tabStats.Text = "Статистика";
            this.tabStats.UseVisualStyleBackColor = true;
            // 
            // dataGridTasksList
            // 
            this.dataGridTasksList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridTasksList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridTasksList.Location = new System.Drawing.Point(29, 111);
            this.dataGridTasksList.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dataGridTasksList.Name = "dataGridTasksList";
            this.dataGridTasksList.Size = new System.Drawing.Size(653, 580);
            this.dataGridTasksList.TabIndex = 0;
            this.dataGridTasksList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridTasksList_CellContentClick);
            // 
            // searchBox
            // 
            this.searchBox.BackColor = System.Drawing.Color.Silver;
            this.searchBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.searchBox.Location = new System.Drawing.Point(29, 22);
            this.searchBox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.searchBox.Multiline = true;
            this.searchBox.Name = "searchBox";
            this.searchBox.Size = new System.Drawing.Size(472, 34);
            this.searchBox.TabIndex = 1;
            this.searchBox.WordWrap = false;
            this.searchBox.TextChanged += new System.EventHandler(this.searchBox_TextChanged);
            // 
            // filterBoxStatus
            // 
            this.filterBoxStatus.FormattingEnabled = true;
            this.filterBoxStatus.Items.AddRange(new object[] {
            "Все",
            "Новая",
            "В работе",
            "Отложена",
            "Выполнена",
            "Просрочена"});
            this.filterBoxStatus.Location = new System.Drawing.Point(29, 81);
            this.filterBoxStatus.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.filterBoxStatus.Name = "filterBoxStatus";
            this.filterBoxStatus.Size = new System.Drawing.Size(140, 23);
            this.filterBoxStatus.TabIndex = 2;
            this.filterBoxStatus.SelectedIndexChanged += new System.EventHandler(this.filterBoxStatus_SelectedIndexChanged);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(473, 81);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(209, 24);
            this.dateTimePicker1.TabIndex = 3;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // btnAddTask
            // 
            this.btnAddTask.Location = new System.Drawing.Point(509, 22);
            this.btnAddTask.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnAddTask.Name = "btnAddTask";
            this.btnAddTask.Size = new System.Drawing.Size(140, 35);
            this.btnAddTask.TabIndex = 5;
            this.btnAddTask.Text = "Добавить";
            this.btnAddTask.UseVisualStyleBackColor = true;
            this.btnAddTask.Click += new System.EventHandler(this.btnAddTask_Click);
            // 
            // filterBoxPriority
            // 
            this.filterBoxPriority.FormattingEnabled = true;
            this.filterBoxPriority.Items.AddRange(new object[] {
            "Все",
            "1 - высокий",
            "2",
            "3 - средний",
            "4",
            "5 - низкий"});
            this.filterBoxPriority.Location = new System.Drawing.Point(325, 81);
            this.filterBoxPriority.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.filterBoxPriority.Name = "filterBoxPriority";
            this.filterBoxPriority.Size = new System.Drawing.Size(140, 23);
            this.filterBoxPriority.TabIndex = 6;
            this.filterBoxPriority.SelectedIndexChanged += new System.EventHandler(this.filterBoxPriority_SelectedIndexChanged);
            // 
            // btnEditTask
            // 
            this.btnEditTask.Location = new System.Drawing.Point(139, 698);
            this.btnEditTask.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnEditTask.Name = "btnEditTask";
            this.btnEditTask.Size = new System.Drawing.Size(140, 35);
            this.btnEditTask.TabIndex = 7;
            this.btnEditTask.Text = "Редактировать";
            this.btnEditTask.UseVisualStyleBackColor = true;
            this.btnEditTask.Click += new System.EventHandler(this.btnEditTask_Click);
            // 
            // btnDeleteTask
            // 
            this.btnDeleteTask.BackColor = System.Drawing.Color.RosyBrown;
            this.btnDeleteTask.Location = new System.Drawing.Point(286, 698);
            this.btnDeleteTask.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnDeleteTask.Name = "btnDeleteTask";
            this.btnDeleteTask.Size = new System.Drawing.Size(140, 35);
            this.btnDeleteTask.TabIndex = 8;
            this.btnDeleteTask.Text = "Удалить";
            this.btnDeleteTask.UseVisualStyleBackColor = false;
            this.btnDeleteTask.Click += new System.EventHandler(this.btnDeleteTask_Click);
            // 
            // btnMarkDoneTask
            // 
            this.btnMarkDoneTask.Location = new System.Drawing.Point(433, 698);
            this.btnMarkDoneTask.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnMarkDoneTask.Name = "btnMarkDoneTask";
            this.btnMarkDoneTask.Size = new System.Drawing.Size(140, 35);
            this.btnMarkDoneTask.TabIndex = 9;
            this.btnMarkDoneTask.Text = "Выполнено";
            this.btnMarkDoneTask.UseVisualStyleBackColor = true;
            this.btnMarkDoneTask.Click += new System.EventHandler(this.btnMarkDoneTask_Click);
            // 
            // filterBoxCategory
            // 
            this.filterBoxCategory.FormattingEnabled = true;
            this.filterBoxCategory.Items.AddRange(new object[] {
            "Все",
            "Учёба",
            "Работа",
            "Личное"});
            this.filterBoxCategory.Location = new System.Drawing.Point(177, 81);
            this.filterBoxCategory.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.filterBoxCategory.Name = "filterBoxCategory";
            this.filterBoxCategory.Size = new System.Drawing.Size(140, 23);
            this.filterBoxCategory.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 17);
            this.label1.TabIndex = 11;
            this.label1.Text = "Поиск";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 17);
            this.label2.TabIndex = 12;
            this.label2.Text = "Статус";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(174, 61);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 17);
            this.label3.TabIndex = 13;
            this.label3.Text = "Категория";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(322, 61);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 17);
            this.label4.TabIndex = 14;
            this.label4.Text = "Приоритет";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(470, 61);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(66, 17);
            this.label5.TabIndex = 15;
            this.label5.Text = "Дедлайн";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(726, 786);
            this.Controls.Add(this.tabControl1);
            this.Font = new System.Drawing.Font("Roboto", 10F);
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "MainForm";
            this.Text = "TaskReady";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabTasks.ResumeLayout(false);
            this.tabTasks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridTasksList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabTasks;
        private System.Windows.Forms.TabPage tabCalendar;
        private System.Windows.Forms.Button btnAddTask;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.ComboBox filterBoxStatus;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.DataGridView dataGridTasksList;
        internal System.Windows.Forms.TabPage tabStats;
        private System.Windows.Forms.ComboBox filterBoxPriority;
        private System.Windows.Forms.Button btnMarkDoneTask;
        private System.Windows.Forms.Button btnDeleteTask;
        private System.Windows.Forms.Button btnEditTask;
        private System.Windows.Forms.ComboBox filterBoxCategory;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}

