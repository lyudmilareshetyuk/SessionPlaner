using SessionPlanner.Models;
using System;
using System.Drawing;
using System.Windows.Forms;
using TS2 = SessionPlanner.Models.TaskStatus;

namespace SessionPlaner.Views
{
    public partial class TaskBoardControl : UserControl
    {
        public TaskBoardControl()
        {
            InitializeComponent();
        }

        private void buttonAddTask_Click(object sender, EventArgs e)
        {
            // Для теста — создаём задачу с фиксированными данными
            var newTask = new TaskItem("Новая задача", "Описание новой задачи", TS2.Planned);
            var card = CreateTaskCard(newTask);
            flowPlanned.Controls.Add(card);
        }

        private Panel CreateTaskCard(TaskItem task)
        {
            var card = new Panel();
            card.Size = new Size(222, 90);
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Margin = new Padding(5);

            // Заголовок
            var lblTitle = new Label();
            lblTitle.Text = task.Title;
            lblTitle.Font = new Font("Arial", 8, FontStyle.Bold);
            lblTitle.Location = new Point(5, 5);
            lblTitle.AutoSize = true;

            // Описание
            var lblDesc = new Label();
            lblDesc.Text = task.Description;
            lblDesc.Location = new Point(5, 30);
            lblDesc.Size = new Size(210, 30);
            lblDesc.ForeColor = Color.Gray;
            lblDesc.AutoSize = false;

            // Кнопка "Удалить"
            var btnDelete = new Button();
            btnDelete.Text = "Удалить";
            btnDelete.Size = new Size(60, 20);
            btnDelete.Location = new Point(2, 65);
            btnDelete.Font = new Font("Arial", 7);
            btnDelete.Click += (s, e) =>
            {
                if (card.Parent != null)
                    card.Parent.Controls.Remove(card);
            };

            // Кнопка "Редактировать"
            var btnEdit = new Button();
            btnEdit.Text = "Редактировать";
            btnEdit.Size = new Size(90, 20);
            btnEdit.Location = new Point(62, 65);
            btnEdit.Font = new Font("Arial", 7);
            btnEdit.Click += (s, e) =>
            {
                MessageBox.Show($"Редактируем: {task.Title}\nОписание: {task.Description}");
            };

            // Кнопка действия (динамическая)
            var btnAction = new Button();
            btnAction.Size = new Size(68, 20);
            btnAction.Location = new Point(150, 65);
            btnAction.Font = new Font("Arial", 7);

            // Добавляем все контролы
            card.Controls.AddRange(new Control[] { lblTitle, lblDesc, btnDelete, btnEdit, btnAction });

            // Инициализируем кнопку согласно текущему статусу задачи
            UpdateActionButton(btnAction, task, card);

            return card;
        }

        private void UpdateActionButton(Button btnAction, TaskItem task, Panel card)
        {
            // Отписываемся от всех старых обработчиков (на всякий случай)
            btnAction.Click -= (s, e) => { };

            // Устанавливаем текст и обработчик в зависимости от статуса
            switch (task.Status)
            {
                case TS2.Planned:
                    btnAction.Text = "Начать";
                    btnAction.Click += (s, e) =>
                    {
                        task.Status = TS2.InProgress;
                        flowPlanned.Controls.Remove(card);
                        flowInProgress.Controls.Add(card);
                        UpdateActionButton(btnAction, task, card); // обновляем кнопку
                    };
                    break;

                case TS2.InProgress:
                    btnAction.Text = "Завершить";
                    btnAction.Click += (s, e) =>
                    {
                        task.Status = TS2.Done;
                        flowInProgress.Controls.Remove(card);
                        flowDone.Controls.Add(card);
                        UpdateActionButton(btnAction, task, card); // теперь будет "Вернуть"
                    };
                    break;

                case TS2.Done:
                    btnAction.Text = "Вернуть";
                    btnAction.Click += (s, e) =>
                    {
                        task.Status = TS2.InProgress;
                        flowDone.Controls.Remove(card);
                        flowInProgress.Controls.Add(card);
                        UpdateActionButton(btnAction, task, card); // снова "Завершить"
                    };
                    break;
            }
        }

        // Заглушки для обработчиков меток (можно удалить, если не нужны)
        private void label1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
    }
}
