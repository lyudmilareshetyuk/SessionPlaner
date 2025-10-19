using SessionPlaner.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SessionPlaner
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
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

        private void buttonTimeRecomendation_Click(object sender, EventArgs e)
        {

        }

        private void buttonAboutProgramm_Click(object sender, EventArgs e)
        {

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

        }
    }
}
