using SessionPlanner.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            private void btnAddTask_Click(object sender, EventArgs e)
            {
                // Для теста — создаём задачу с фиксированными данными
                var newTask = new TaskItem("Новая задача", "Описание новой задачи", TaskStatus.Planned);

                // Создаём карточку
                var card = CreateTaskCard(newTask);

                // Добавляем в первую панель
                flowPlanned.Controls.Add(card);
            }
        }
        private Panel CreateTaskCard(TaskItem task)
        {
            var card = new Panel();
            card.Size = new Size(250, 80);
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Margin = new Padding(5);

            // Текст заголовка
            var lblTitle = new Label();
            lblTitle.Text = task.Title;
            lblTitle.Font = new Font("Arial", 9, FontStyle.Bold);
            lblTitle.Location = new Point(5, 5);
            lblTitle.AutoSize = true;

            // Текст описания
            var lblDesc = new Label();
            lblDesc.Text = task.Description;
            lblDesc.Location = new Point(5, 30);
            lblDesc.Width = 240;
            lblDesc.Height = 30;
            lblDesc.AutoSize = false;
            lblDesc.ForeColor = Color.Gray;

            // Кнопка "Удалить"
            var btnDelete = new Button();
            btnDelete.Text = "Удалить";
            btnDelete.Size = new Size(60, 25);
            btnDelete.Location = new Point(5, 50);
            btnDelete.Click += (s, e) =>
            {
                // Удаляем карточку из родительской панели
                if (card.Parent != null)
                    card.Parent.Controls.Remove(card);
            };

            // Кнопка "Редактировать"
            var btnEdit = new Button();
            btnEdit.Text = "Редактировать";
            btnEdit.Size = new Size(80, 25);
            btnEdit.Location = new Point(70, 50);
            btnEdit.Click += (s, e) =>
            {
                // Пока просто показываем сообщение
                MessageBox.Show($"Редактируем: {task.Title}\nОписание: {task.Description}");
            };

            // Кнопка "Начать" или "Завершить" — зависит от статуса
            var btnAction = new Button();

            if (task.Status == TaskStatus.Planned)
            {
                btnAction.Text = "Начать";
                btnAction.Location = new Point(155, 50);
                btnAction.Click += (s, e) =>
                {
                    // Меняем статус
                    task.Status = TaskStatus.InProgress;
                    // Удаляем из текущей панели
                    card.Parent.Controls.Remove(card);
                    // Добавляем во вторую панель
                    flowInProgress.Controls.Add(card);
                    // Меняем текст кнопки
                    btnAction.Text = "Завершить";
                    // Обновляем обработчик
                    btnAction.Click -= (sender, args) => { };
                    btnAction.Click += (s2, e2) =>
                    {
                        task.Status = TaskStatus.Done;
                        card.Parent.Controls.Remove(card);
                        flowDone.Controls.Add(card);
                    };
                };
            }
            else if (task.Status == TaskStatus.InProgress)
            {
                btnAction.Text = "Завершить";
                btnAction.Location = new Point(155, 50);
                btnAction.Click += (s, e) =>
                {
                    task.Status = TaskStatus.Done;
                    card.Parent.Controls.Remove(card);
                    flowDone.Controls.Add(card);
                };
            }
            else if (task.Status == TaskStatus.Done)
            {
                btnAction.Text = "Вернуть";
                btnAction.Location = new Point(155, 50);
                btnAction.Click += (s, e) =>
                {
                    task.Status = TaskStatus.InProgress;
                    card.Parent.Controls.Remove(card);
                    flowInProgress.Controls.Add(card);
                };
            }

            // Добавляем все элементы в карточку
            card.Controls.AddRange(new Control[] { lblTitle, lblDesc, btnDelete, btnEdit, btnAction });

            return card;
        }
    }
}
