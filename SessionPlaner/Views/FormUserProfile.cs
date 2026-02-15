using SessionPlaner.Models;
using SessionPlaner.Services;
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
    public partial class FormUserProfile : Form
    {
        public FormUserProfile()
        {
            InitializeComponent();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (panel1.Controls.Count >= 25)
            {
                MessageBox.Show("Максимальное количество дисциплин — 25!",
                                "Внимание!",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            // Создаём новую строку
            Panel newRow = new Panel();
            newRow.Dock = DockStyle.Top;
            newRow.Height = 28;
            newRow.Margin = new Padding(0, 5, 0, 0);

            // Поле "Дисциплина"
            TextBox txtDiscipline = new TextBox();
            txtDiscipline.Dock = DockStyle.Left;
            txtDiscipline.Width = 150;
            txtDiscipline.MaxLength = 25;

            // Поле "Дата сдачи"
            DateTimePicker dtpDate = new DateTimePicker();
            dtpDate.Dock = DockStyle.Left;
            dtpDate.Width = 100;
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.MinDate = DateTime.Today.AddDays(1);
            dtpDate.Value = DateTime.Today.AddDays(1);

            // Поле "Форма контроля"
            ComboBox cboControl = new ComboBox();
            cboControl.Dock = DockStyle.Left;
            cboControl.Width = 120;
            cboControl.DropDownStyle = ComboBoxStyle.DropDownList;
            cboControl.Items.AddRange(new object[] {"Зачёт", "Экзамен"});
            cboControl.SelectedIndex = 0;

            // Кнопка "Удалить"
            Button btnDelete = new Button();
            btnDelete.Text = "Удалить";
            btnDelete.Dock = DockStyle.Left;
            btnDelete.Width = 70;
            btnDelete.Click += (s, arg) => {
                panel1.Controls.Remove(newRow);
            };

            // Добавляем элементы в строку
            newRow.Controls.Add(btnDelete);
            newRow.Controls.Add(cboControl);
            newRow.Controls.Add(dtpDate);
            newRow.Controls.Add(txtDiscipline);

            // Добавляем строку в контейнер
            panel1.Controls.Add(newRow);
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            List<Discipline> disciplines = new List<Discipline>();
            foreach (Control ctrl in panel1.Controls)
            {
                if (ctrl is Panel rowPanel)
                {
                    // Берём контролы по порядку (как они добавлены в строку)
                    TextBox txtDiscipline = (TextBox)rowPanel.Controls[3];  // Дисциплина
                    if (string.IsNullOrWhiteSpace(txtDiscipline.Text)) continue;
                    DateTimePicker dtpDate = (DateTimePicker)rowPanel.Controls[2];  // Дата
                    ComboBox cboControl = (ComboBox)rowPanel.Controls[1];  // Форма контроля

                    // Создаём объект дисциплины и заполняем данные
                    Discipline discipline = new Discipline
                    {
                        Subject = txtDiscipline.Text,  // Название дисциплины
                        Date = dtpDate.Value,          // Дата экзамена/зачёта
                                                       // Сохраняем вид контроля (Экзамен/Зачёт)
                        ControlType = cboControl.SelectedItem.ToString()
                    };

                    // Добавляем в список
                    disciplines.Add(discipline);
                }
            }

            // Передаём данные в сервис (как указано в структуре проекта)
            TimeManagementService service = new TimeManagementService();
            service.ProcessDisciplines(disciplines);


            this.Close();
        }
    }
}
