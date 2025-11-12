using SessionPlaner.Models;
using SessionPlanner.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SessionPlaner
{
    public partial class AnalyticsControl : UserControl
    {
        private List<TaskItem> _tasks;
        private List<Discipline> _Discipline;

        public AnalyticsControl(List<TaskItem> tasks, List<Discipline> Discipline)
        {
            InitializeComponent();
            _tasks = tasks ?? new List<TaskItem>();
            _Discipline = Discipline ?? new List<Discipline>();

            UpdateAnalytics();
        }

        private void UpdateAnalytics()
        {
            // 1. Выполнено сегодня
            var today = DateTime.Today;
            int completedToday = _tasks.Count(t => t.Status == TaskStatus.Done && t.CreatedDate.Date == today);
            labelToday.Text = completedToday.ToString() + " задача(и)";

            // 2. Всего выполнено
            int totalCompleted = _tasks.Count(t => t.Status == TaskStatus.Done);
            labelTotal.Text = totalCompleted.ToString() + " задача(и)";

            // 3. До ближайшего экзамена
            var upcomingDiscipline = _Discipline.FindAll(e => e.Date >= today);
            if (upcomingDiscipline.Count > 0)
            {
                var nearestExam = upcomingDiscipline[0];
                foreach (var exam in upcomingDiscipline)
                {
                    if (exam.Date < nearestExam.Date)
                        nearestExam = exam;
                }

                int daysLeft = (nearestExam.Date - today).Days;
                labelToExam.Text = $"{daysLeft} дней";
                labelSubject.Text = "по дисциплине " + nearestExam.Subject;
            }
            else
            {
                labelToExam.Text = "—";
                labelSubject.Text = "Нет запланированных экзаменов";
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
