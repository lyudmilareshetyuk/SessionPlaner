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
            this.buttonCalendar = new System.Windows.Forms.Button();
            this.buttonTaskboard = new System.Windows.Forms.Button();
            this.buttonSubjectList = new System.Windows.Forms.Button();
            this.buttonAnalytics = new System.Windows.Forms.Button();
            this.buttonUserProfile = new System.Windows.Forms.Button();
            this.buttonTimeRecomendation = new System.Windows.Forms.Button();
            this.buttonAboutProgramm = new System.Windows.Forms.Button();
            this.panelUser = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // buttonExit
            // 
            this.buttonExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonExit.Location = new System.Drawing.Point(487, 0);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(81, 26);
            this.buttonExit.TabIndex = 1;
            this.buttonExit.Text = "Выход";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // buttonCalendar
            // 
            this.buttonCalendar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonCalendar.Location = new System.Drawing.Point(0, 45);
            this.buttonCalendar.Name = "buttonCalendar";
            this.buttonCalendar.Size = new System.Drawing.Size(149, 23);
            this.buttonCalendar.TabIndex = 2;
            this.buttonCalendar.Text = "Календарь";
            this.buttonCalendar.UseVisualStyleBackColor = true;
            this.buttonCalendar.Click += new System.EventHandler(this.buttonCalendar_Click);
            // 
            // buttonTaskboard
            // 
            this.buttonTaskboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonTaskboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonTaskboard.Location = new System.Drawing.Point(0, 101);
            this.buttonTaskboard.Name = "buttonTaskboard";
            this.buttonTaskboard.Size = new System.Drawing.Size(149, 26);
            this.buttonTaskboard.TabIndex = 3;
            this.buttonTaskboard.Text = "Доска задач";
            this.buttonTaskboard.UseVisualStyleBackColor = true;
            this.buttonTaskboard.Click += new System.EventHandler(this.buttonTaskboard_Click);
            // 
            // buttonSubjectList
            // 
            this.buttonSubjectList.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSubjectList.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonSubjectList.Location = new System.Drawing.Point(0, 74);
            this.buttonSubjectList.Name = "buttonSubjectList";
            this.buttonSubjectList.Size = new System.Drawing.Size(149, 21);
            this.buttonSubjectList.TabIndex = 4;
            this.buttonSubjectList.Text = "Перечень дисциплин";
            this.buttonSubjectList.UseVisualStyleBackColor = true;
            this.buttonSubjectList.Click += new System.EventHandler(this.buttonSubjectList_Click);
            // 
            // buttonAnalytics
            // 
            this.buttonAnalytics.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonAnalytics.Location = new System.Drawing.Point(0, 133);
            this.buttonAnalytics.Name = "buttonAnalytics";
            this.buttonAnalytics.Size = new System.Drawing.Size(149, 23);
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
            this.buttonUserProfile.Size = new System.Drawing.Size(149, 26);
            this.buttonUserProfile.TabIndex = 6;
            this.buttonUserProfile.Text = "Профиль пользователя";
            this.buttonUserProfile.UseVisualStyleBackColor = true;
            this.buttonUserProfile.Click += new System.EventHandler(this.buttonUserProfile_Click);
            // 
            // buttonTimeRecomendation
            // 
            this.buttonTimeRecomendation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonTimeRecomendation.Location = new System.Drawing.Point(155, 0);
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
            this.buttonAboutProgramm.Location = new System.Drawing.Point(389, 0);
            this.buttonAboutProgramm.Name = "buttonAboutProgramm";
            this.buttonAboutProgramm.Size = new System.Drawing.Size(92, 26);
            this.buttonAboutProgramm.TabIndex = 8;
            this.buttonAboutProgramm.Text = "О программе";
            this.buttonAboutProgramm.UseVisualStyleBackColor = true;
            this.buttonAboutProgramm.Click += new System.EventHandler(this.buttonAboutProgramm_Click);
            // 
            // panelUser
            // 
            this.panelUser.Location = new System.Drawing.Point(155, 45);
            this.panelUser.Name = "panelUser";
            this.panelUser.Size = new System.Drawing.Size(633, 329);
            this.panelUser.TabIndex = 9;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelUser);
            this.Controls.Add(this.buttonAboutProgramm);
            this.Controls.Add(this.buttonTimeRecomendation);
            this.Controls.Add(this.buttonUserProfile);
            this.Controls.Add(this.buttonAnalytics);
            this.Controls.Add(this.buttonSubjectList);
            this.Controls.Add(this.buttonTaskboard);
            this.Controls.Add(this.buttonCalendar);
            this.Controls.Add(this.buttonExit);
            this.Name = "MainForm";
            this.Text = "Session Planer";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.Button buttonCalendar;
        private System.Windows.Forms.Button buttonTaskboard;
        private System.Windows.Forms.Button buttonSubjectList;
        private System.Windows.Forms.Button buttonAnalytics;
        private System.Windows.Forms.Button buttonUserProfile;
        private System.Windows.Forms.Button buttonTimeRecomendation;
        private System.Windows.Forms.Button buttonAboutProgramm;
        private System.Windows.Forms.Panel panelUser;
    }
}

