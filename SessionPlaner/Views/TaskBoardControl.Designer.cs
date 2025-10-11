namespace SessionPlaner.Views
{
    partial class TaskBoardControl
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.flowLayoutPanelTasksPlan = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanelTasksProcess = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanelTasksDone = new System.Windows.Forms.FlowLayoutPanel();
            this.buttonAddTask = new System.Windows.Forms.Button();
            this.flowLayoutPanelTasksPlan.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanelTasksPlan
            // 
            this.flowLayoutPanelTasksPlan.Controls.Add(this.buttonAddTask);
            this.flowLayoutPanelTasksPlan.Location = new System.Drawing.Point(43, 26);
            this.flowLayoutPanelTasksPlan.Name = "flowLayoutPanelTasksPlan";
            this.flowLayoutPanelTasksPlan.Size = new System.Drawing.Size(204, 354);
            this.flowLayoutPanelTasksPlan.TabIndex = 0;
            // 
            // flowLayoutPanelTasksProcess
            // 
            this.flowLayoutPanelTasksProcess.Location = new System.Drawing.Point(304, 26);
            this.flowLayoutPanelTasksProcess.Name = "flowLayoutPanelTasksProcess";
            this.flowLayoutPanelTasksProcess.Size = new System.Drawing.Size(209, 354);
            this.flowLayoutPanelTasksProcess.TabIndex = 1;
            // 
            // flowLayoutPanelTasksDone
            // 
            this.flowLayoutPanelTasksDone.Location = new System.Drawing.Point(565, 26);
            this.flowLayoutPanelTasksDone.Name = "flowLayoutPanelTasksDone";
            this.flowLayoutPanelTasksDone.Size = new System.Drawing.Size(188, 354);
            this.flowLayoutPanelTasksDone.TabIndex = 2;
            // 
            // buttonAddTask
            // 
            this.buttonAddTask.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonAddTask.Location = new System.Drawing.Point(5, 5);
            this.buttonAddTask.Margin = new System.Windows.Forms.Padding(5);
            this.buttonAddTask.Name = "buttonAddTask";
            this.buttonAddTask.Size = new System.Drawing.Size(125, 22);
            this.buttonAddTask.TabIndex = 0;
            this.buttonAddTask.Text = "Добавить задачу";
            this.buttonAddTask.UseVisualStyleBackColor = true;
            this.buttonAddTask.Click += new System.EventHandler(this.buttonAddTask_Click);
            // 
            // TaskBoardControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.flowLayoutPanelTasksDone);
            this.Controls.Add(this.flowLayoutPanelTasksProcess);
            this.Controls.Add(this.flowLayoutPanelTasksPlan);
            this.Name = "TaskBoardControl";
            this.Size = new System.Drawing.Size(819, 383);
            this.flowLayoutPanelTasksPlan.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelTasksPlan;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelTasksProcess;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelTasksDone;
        private System.Windows.Forms.Button buttonAddTask;
    }
}
