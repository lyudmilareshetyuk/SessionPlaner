using SessionPlaner.Models;
using SessionPlaner.Views;
using SessionPlanner.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using TS = SessionPlanner.Models.TaskStatus;
using System.Windows.Forms;
using SessionPlaner.Presenters;
using System.Runtime.InteropServices;


namespace SessionPlaner
{
    public partial class MainForm : Form, IMainView
    {
        private readonly MainPresenter _presenter;
        private readonly IMainModel _model;

        public MainForm()
        {
            InitializeComponent();
            _model = null;
            _presenter = new MainPresenter(this, _model);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ShowWelcomeMessage();
        }

        private void ShowWelcomeMessage()
        {
            panelUser.Controls.Clear();

            var label = new Label
            {
                Text = "Выберите раздел ..Профиль пользователя.. чтобы задать индивидуальные параметры работы",
                Font = new Font("Arial", 12),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            panelUser.Controls.Add(label);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (Pen pen = new Pen(Color.LightGray, 1))
            {
                e.Graphics.DrawLine(pen, 2, 30, 1920, 30);
                e.Graphics.DrawLine(pen, 152, 0, 152, 768);
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonUserProfile_Click(object sender, EventArgs e)
        {

        }

        public event EventHandler ShowTimeManagementRecommendationsRequested;

        private void buttonTimeRecomendation_Click(object sender, EventArgs e)
        {
            ShowTimeManagementRecommendationsRequested?.Invoke(this, EventArgs.Empty);
        }

        private void buttonAboutProgramm_Click(object sender, EventArgs e)
        {
            string message = "Планировщик задач.\n" +
                    "Версия бета.\n" +
                    "Программа предназначена для планирования времени в период сессии с использованием технологий тайм-менеджмента.";

            string caption = "О программе";

            MessageBox.Show(this, message, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonCalendar_Click(object sender, EventArgs e)
        {
            panelUser.Controls.Clear();
            var calendarControl = new CalendarControl();
            calendarControl.Dock = DockStyle.Fill;
            panelUser.Controls.Add(calendarControl);
        }

        private void buttonSubjectList_Click(object sender, EventArgs e)
        {

        }

        private void buttonTaskboard_Click(object sender, EventArgs e)
        {
            panelUser.Controls.Clear();
            var taskBoard = new TaskBoardControl();
            taskBoard.Dock = DockStyle.Fill;
            panelUser.Controls.Add(taskBoard);
        }

        private void buttonAnalytics_Click(object sender, EventArgs e)
        {
            // Очищаем панель
            panelUser.Controls.Clear();

            // Здесь нужно передать списки задач и экзаменов
            // Предположим, что у вас есть глобальные списки (например, в Presenter или Profile)

            // Пример заглушки:
            var fakeTasks = new List<TaskItem>
    {
        new TaskItem("Математика", "Решить задачи", TS.Done) { CreatedDate = DateTime.Today },
        new TaskItem("Физика", "Подготовить лабораторную", TS.Done) { CreatedDate = DateTime.Today },
        new TaskItem("Программирование", "Написать код", TS.Planned) { CreatedDate = DateTime.Today }
    };

            var fakeExams = new List<Discipline>
    {
        new Discipline { Subject = "Математика", Date = DateTime.Today.AddDays(7) },
        new Discipline { Subject = "Физика", Date = DateTime.Today.AddDays(14) }
    };

            // Создаём контроль
            var analyticsControl = new AnalyticsControl(fakeTasks, fakeExams);
            analyticsControl.Dock = DockStyle.Fill;

            // Добавляем на панель
            panelUser.Controls.Add(analyticsControl);
        }
    }
}
