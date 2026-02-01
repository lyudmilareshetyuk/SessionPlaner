namespace SessionPlaner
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
            this.buttonExit = new System.Windows.Forms.Button();
            this.buttonTaskboard = new System.Windows.Forms.Button();
            this.buttonTrainingSchedule = new System.Windows.Forms.Button();
            this.buttonAnalytics = new System.Windows.Forms.Button();
            this.buttonUserProfile = new System.Windows.Forms.Button();
            this.buttonTimeRecomendation = new System.Windows.Forms.Button();
            this.buttonAboutProgramm = new System.Windows.Forms.Button();
            this.panelUser = new System.Windows.Forms.Panel();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.SuspendLayout();
            // 
            // buttonExit
            // 
            this.buttonExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonExit.Location = new System.Drawing.Point(508, 0);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(81, 26);
            this.buttonExit.TabIndex = 1;
            this.buttonExit.Text = "Выход";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // buttonTaskboard
            // 
            this.buttonTaskboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonTaskboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonTaskboard.Location = new System.Drawing.Point(0, 67);
            this.buttonTaskboard.Name = "buttonTaskboard";
            this.buttonTaskboard.Size = new System.Drawing.Size(164, 26);
            this.buttonTaskboard.TabIndex = 3;
            this.buttonTaskboard.Text = "Доска задач";
            this.buttonTaskboard.UseVisualStyleBackColor = true;
            this.buttonTaskboard.Click += new System.EventHandler(this.buttonTaskboard_Click);
            // 
            // buttonTrainingSchedule
            // 
            this.buttonTrainingSchedule.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonTrainingSchedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonTrainingSchedule.Location = new System.Drawing.Point(0, 32);
            this.buttonTrainingSchedule.Name = "buttonTrainingSchedule";
            this.buttonTrainingSchedule.Size = new System.Drawing.Size(164, 29);
            this.buttonTrainingSchedule.TabIndex = 4;
            this.buttonTrainingSchedule.Text = "Учебный график";
            this.buttonTrainingSchedule.UseVisualStyleBackColor = true;
            this.buttonTrainingSchedule.Click += new System.EventHandler(this.buttonTrainingSchedule_Click);
            // 
            // buttonAnalytics
            // 
            this.buttonAnalytics.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonAnalytics.Location = new System.Drawing.Point(0, 99);
            this.buttonAnalytics.Name = "buttonAnalytics";
            this.buttonAnalytics.Size = new System.Drawing.Size(164, 27);
            this.buttonAnalytics.TabIndex = 5;
            this.buttonAnalytics.Text = "Аналитика";
            this.buttonAnalytics.UseVisualStyleBackColor = true;
            this.buttonAnalytics.Click += new System.EventHandler(this.buttonAnalytics_Click);
            // 
            // buttonUserProfile
            // 
            this.buttonUserProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonUserProfile.Location = new System.Drawing.Point(0, 0);
            this.buttonUserProfile.Name = "buttonUserProfile";
            this.buttonUserProfile.Size = new System.Drawing.Size(164, 26);
            this.buttonUserProfile.TabIndex = 6;
            this.buttonUserProfile.Text = "Профиль пользователя";
            this.buttonUserProfile.UseVisualStyleBackColor = true;
            this.buttonUserProfile.Click += new System.EventHandler(this.buttonUserProfile_Click);
            // 
            // buttonTimeRecomendation
            // 
            this.buttonTimeRecomendation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonTimeRecomendation.Location = new System.Drawing.Point(176, 0);
            this.buttonTimeRecomendation.Name = "buttonTimeRecomendation";
            this.buttonTimeRecomendation.Size = new System.Drawing.Size(228, 26);
            this.buttonTimeRecomendation.TabIndex = 7;
            this.buttonTimeRecomendation.Text = "Рекомендации по тайм-менеджменту";
            this.buttonTimeRecomendation.UseVisualStyleBackColor = true;
            this.buttonTimeRecomendation.Click += new System.EventHandler(this.buttonTimeRecomendation_Click);
            // 
            // buttonAboutProgramm
            // 
            this.buttonAboutProgramm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonAboutProgramm.Location = new System.Drawing.Point(410, 0);
            this.buttonAboutProgramm.Name = "buttonAboutProgramm";
            this.buttonAboutProgramm.Size = new System.Drawing.Size(92, 26);
            this.buttonAboutProgramm.TabIndex = 8;
            this.buttonAboutProgramm.Text = "О программе";
            this.buttonAboutProgramm.UseVisualStyleBackColor = true;
            this.buttonAboutProgramm.Click += new System.EventHandler(this.buttonAboutProgramm_Click);
            // 
            // panelUser
            // 
            this.panelUser.Location = new System.Drawing.Point(176, 47);
            this.panelUser.Name = "panelUser";
            this.panelUser.Size = new System.Drawing.Size(749, 360);
            this.panelUser.TabIndex = 9;
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.Location = new System.Drawing.Point(0, 138);
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.TabIndex = 10;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(937, 419);
            this.Controls.Add(this.monthCalendar1);
            this.Controls.Add(this.panelUser);
            this.Controls.Add(this.buttonAboutProgramm);
            this.Controls.Add(this.buttonTimeRecomendation);
            this.Controls.Add(this.buttonUserProfile);
            this.Controls.Add(this.buttonAnalytics);
            this.Controls.Add(this.buttonTrainingSchedule);
            this.Controls.Add(this.buttonTaskboard);
            this.Controls.Add(this.buttonExit);
            this.Name = "MainForm";
            this.Text = "Session Planer";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.Button buttonTaskboard;
        private System.Windows.Forms.Button buttonTrainingSchedule;
        private System.Windows.Forms.Button buttonAnalytics;
        private System.Windows.Forms.Button buttonUserProfile;
        private System.Windows.Forms.Button buttonTimeRecomendation;
        private System.Windows.Forms.Button buttonAboutProgramm;
        private System.Windows.Forms.Panel panelUser;
        private System.Windows.Forms.MonthCalendar monthCalendar1;
    }
}

