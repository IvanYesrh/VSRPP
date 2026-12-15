namespace Lab1
{
    partial class ProfileForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        private void InitializeComponent()
        {
            this.lblGreeting = new System.Windows.Forms.Label();
            this.gbPersonal = new System.Windows.Forms.GroupBox();
            this.lblLoginCaption = new System.Windows.Forms.Label();
            this.lblLoginValue = new System.Windows.Forms.Label();
            this.lblNameCaption = new System.Windows.Forms.Label();
            this.lblNameValue = new System.Windows.Forms.Label();
            this.lblBirthCaption = new System.Windows.Forms.Label();
            this.lblBirthValue = new System.Windows.Forms.Label();
            this.lblAgeCaption = new System.Windows.Forms.Label();
            this.lblAgeValue = new System.Windows.Forms.Label();
            this.lblGenderCaption = new System.Windows.Forms.Label();
            this.lblGenderValue = new System.Windows.Forms.Label();
            this.lblFacultyCaption = new System.Windows.Forms.Label();
            this.lblFacultyValue = new System.Windows.Forms.Label();
            this.lblEmailCaption = new System.Windows.Forms.Label();
            this.lblEmailValue = new System.Windows.Forms.Label();
            this.gbSubscription = new System.Windows.Forms.GroupBox();
            this.chkSubscribe = new System.Windows.Forms.CheckBox();
            this.txtSubEmail = new System.Windows.Forms.TextBox();
            this.btnSaveSub = new System.Windows.Forms.Button();
            this.gbUsers = new System.Windows.Forms.GroupBox();
            this.lblUsersHint = new System.Windows.Forms.Label();
            this.lstUsers = new System.Windows.Forms.ListBox();
            this.btnLogout = new System.Windows.Forms.Button();
            this.gbPersonal.SuspendLayout();
            this.gbSubscription.SuspendLayout();
            this.gbUsers.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblGreeting
            // 
            this.lblGreeting.AutoSize = true;
            this.lblGreeting.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblGreeting.Location = new System.Drawing.Point(20, 15);
            this.lblGreeting.Name = "lblGreeting";
            this.lblGreeting.Size = new System.Drawing.Size(200, 25);
            this.lblGreeting.TabIndex = 0;
            this.lblGreeting.Text = "Здравствуйте!";
            // 
            // gbPersonal
            // 
            this.gbPersonal.Controls.Add(this.lblLoginCaption);
            this.gbPersonal.Controls.Add(this.lblLoginValue);
            this.gbPersonal.Controls.Add(this.lblNameCaption);
            this.gbPersonal.Controls.Add(this.lblNameValue);
            this.gbPersonal.Controls.Add(this.lblBirthCaption);
            this.gbPersonal.Controls.Add(this.lblBirthValue);
            this.gbPersonal.Controls.Add(this.lblAgeCaption);
            this.gbPersonal.Controls.Add(this.lblAgeValue);
            this.gbPersonal.Controls.Add(this.lblGenderCaption);
            this.gbPersonal.Controls.Add(this.lblGenderValue);
            this.gbPersonal.Controls.Add(this.lblFacultyCaption);
            this.gbPersonal.Controls.Add(this.lblFacultyValue);
            this.gbPersonal.Controls.Add(this.lblEmailCaption);
            this.gbPersonal.Controls.Add(this.lblEmailValue);
            this.gbPersonal.Location = new System.Drawing.Point(20, 55);
            this.gbPersonal.Name = "gbPersonal";
            this.gbPersonal.Size = new System.Drawing.Size(700, 215);
            this.gbPersonal.TabIndex = 1;
            this.gbPersonal.TabStop = false;
            this.gbPersonal.Text = "Личные данные";
            // 
            // lblLoginCaption
            // 
            this.lblLoginCaption.AutoSize = true;
            this.lblLoginCaption.Location = new System.Drawing.Point(20, 22);
            this.lblLoginCaption.Name = "lblLoginCaption";
            this.lblLoginCaption.Size = new System.Drawing.Size(47, 15);
            this.lblLoginCaption.TabIndex = 0;
            this.lblLoginCaption.Text = "Логин:";
            // 
            // lblLoginValue
            // 
            this.lblLoginValue.AutoSize = true;
            this.lblLoginValue.Location = new System.Drawing.Point(160, 22);
            this.lblLoginValue.Name = "lblLoginValue";
            this.lblLoginValue.Size = new System.Drawing.Size(12, 15);
            this.lblLoginValue.TabIndex = 1;
            this.lblLoginValue.Text = "-";
            // 
            // lblNameCaption
            // 
            this.lblNameCaption.AutoSize = true;
            this.lblNameCaption.Location = new System.Drawing.Point(20, 50);
            this.lblNameCaption.Name = "lblNameCaption";
            this.lblNameCaption.Size = new System.Drawing.Size(37, 15);
            this.lblNameCaption.TabIndex = 2;
            this.lblNameCaption.Text = "ФИО:";
            // 
            // lblNameValue
            // 
            this.lblNameValue.AutoSize = true;
            this.lblNameValue.Location = new System.Drawing.Point(160, 50);
            this.lblNameValue.Name = "lblNameValue";
            this.lblNameValue.Size = new System.Drawing.Size(12, 15);
            this.lblNameValue.TabIndex = 3;
            this.lblNameValue.Text = "-";
            // 
            // lblBirthCaption
            // 
            this.lblBirthCaption.AutoSize = true;
            this.lblBirthCaption.Location = new System.Drawing.Point(20, 78);
            this.lblBirthCaption.Name = "lblBirthCaption";
            this.lblBirthCaption.Size = new System.Drawing.Size(93, 15);
            this.lblBirthCaption.TabIndex = 4;
            this.lblBirthCaption.Text = "Дата рождения:";
            // 
            // lblBirthValue
            // 
            this.lblBirthValue.AutoSize = true;
            this.lblBirthValue.Location = new System.Drawing.Point(160, 78);
            this.lblBirthValue.Name = "lblBirthValue";
            this.lblBirthValue.Size = new System.Drawing.Size(12, 15);
            this.lblBirthValue.TabIndex = 5;
            this.lblBirthValue.Text = "-";
            // 
            // lblAgeCaption
            // 
            this.lblAgeCaption.AutoSize = true;
            this.lblAgeCaption.Location = new System.Drawing.Point(20, 106);
            this.lblAgeCaption.Name = "lblAgeCaption";
            this.lblAgeCaption.Size = new System.Drawing.Size(53, 15);
            this.lblAgeCaption.TabIndex = 6;
            this.lblAgeCaption.Text = "Возраст:";
            // 
            // lblAgeValue
            // 
            this.lblAgeValue.AutoSize = true;
            this.lblAgeValue.Location = new System.Drawing.Point(160, 106);
            this.lblAgeValue.Name = "lblAgeValue";
            this.lblAgeValue.Size = new System.Drawing.Size(12, 15);
            this.lblAgeValue.TabIndex = 7;
            this.lblAgeValue.Text = "-";
            // 
            // lblGenderCaption
            // 
            this.lblGenderCaption.AutoSize = true;
            this.lblGenderCaption.Location = new System.Drawing.Point(20, 134);
            this.lblGenderCaption.Name = "lblGenderCaption";
            this.lblGenderCaption.Size = new System.Drawing.Size(33, 15);
            this.lblGenderCaption.TabIndex = 8;
            this.lblGenderCaption.Text = "Пол:";
            // 
            // lblGenderValue
            // 
            this.lblGenderValue.AutoSize = true;
            this.lblGenderValue.Location = new System.Drawing.Point(160, 134);
            this.lblGenderValue.Name = "lblGenderValue";
            this.lblGenderValue.Size = new System.Drawing.Size(12, 15);
            this.lblGenderValue.TabIndex = 9;
            this.lblGenderValue.Text = "-";
            // 
            // lblFacultyCaption
            // 
            this.lblFacultyCaption.AutoSize = true;
            this.lblFacultyCaption.Location = new System.Drawing.Point(20, 162);
            this.lblFacultyCaption.Name = "lblFacultyCaption";
            this.lblFacultyCaption.Size = new System.Drawing.Size(70, 15);
            this.lblFacultyCaption.TabIndex = 10;
            this.lblFacultyCaption.Text = "Факультет:";
            // 
            // lblFacultyValue
            // 
            this.lblFacultyValue.AutoSize = true;
            this.lblFacultyValue.Location = new System.Drawing.Point(160, 162);
            this.lblFacultyValue.Name = "lblFacultyValue";
            this.lblFacultyValue.Size = new System.Drawing.Size(12, 15);
            this.lblFacultyValue.TabIndex = 11;
            this.lblFacultyValue.Text = "-";
            // 
            // lblEmailCaption
            // 
            this.lblEmailCaption.AutoSize = true;
            this.lblEmailCaption.Location = new System.Drawing.Point(20, 190);
            this.lblEmailCaption.Name = "lblEmailCaption";
            this.lblEmailCaption.Size = new System.Drawing.Size(44, 15);
            this.lblEmailCaption.TabIndex = 12;
            this.lblEmailCaption.Text = "E-mail:";
            // 
            // lblEmailValue
            // 
            this.lblEmailValue.AutoSize = true;
            this.lblEmailValue.Location = new System.Drawing.Point(160, 190);
            this.lblEmailValue.Name = "lblEmailValue";
            this.lblEmailValue.Size = new System.Drawing.Size(12, 15);
            this.lblEmailValue.TabIndex = 13;
            this.lblEmailValue.Text = "-";
            // 
            // gbSubscription
            // 
            this.gbSubscription.Controls.Add(this.chkSubscribe);
            this.gbSubscription.Controls.Add(this.txtSubEmail);
            this.gbSubscription.Controls.Add(this.btnSaveSub);
            this.gbSubscription.Location = new System.Drawing.Point(20, 280);
            this.gbSubscription.Name = "gbSubscription";
            this.gbSubscription.Size = new System.Drawing.Size(700, 95);
            this.gbSubscription.TabIndex = 2;
            this.gbSubscription.TabStop = false;
            this.gbSubscription.Text = "Подписка на рассылку";
            // 
            // chkSubscribe
            // 
            this.chkSubscribe.AutoSize = true;
            this.chkSubscribe.Location = new System.Drawing.Point(20, 20);
            this.chkSubscribe.Name = "chkSubscribe";
            this.chkSubscribe.Size = new System.Drawing.Size(220, 19);
            this.chkSubscribe.TabIndex = 0;
            this.chkSubscribe.Text = "Получать рассылку на e-mail";
            this.chkSubscribe.UseVisualStyleBackColor = true;
            this.chkSubscribe.CheckedChanged += new System.EventHandler(this.chkSubscribe_CheckedChanged);
            // 
            // txtSubEmail
            // 
            this.txtSubEmail.Location = new System.Drawing.Point(20, 50);
            this.txtSubEmail.Name = "txtSubEmail";
            this.txtSubEmail.Size = new System.Drawing.Size(460, 23);
            this.txtSubEmail.TabIndex = 1;
            // 
            // btnSaveSub
            // 
            this.btnSaveSub.Location = new System.Drawing.Point(500, 46);
            this.btnSaveSub.Name = "btnSaveSub";
            this.btnSaveSub.Size = new System.Drawing.Size(180, 32);
            this.btnSaveSub.TabIndex = 2;
            this.btnSaveSub.Text = "Сохранить подписку";
            this.btnSaveSub.UseVisualStyleBackColor = true;
            this.btnSaveSub.Click += new System.EventHandler(this.btnSaveSub_Click);
            // 
            // gbUsers
            // 
            this.gbUsers.Controls.Add(this.lblUsersHint);
            this.gbUsers.Controls.Add(this.lstUsers);
            this.gbUsers.Location = new System.Drawing.Point(20, 385);
            this.gbUsers.Name = "gbUsers";
            this.gbUsers.Size = new System.Drawing.Size(700, 150);
            this.gbUsers.TabIndex = 3;
            this.gbUsers.TabStop = false;
            this.gbUsers.Text = "Зарегистрированные пользователи";
            // 
            // lblUsersHint
            // 
            this.lblUsersHint.AutoSize = true;
            this.lblUsersHint.Location = new System.Drawing.Point(20, 18);
            this.lblUsersHint.Name = "lblUsersHint";
            this.lblUsersHint.Size = new System.Drawing.Size(360, 15);
            this.lblUsersHint.TabIndex = 0;
            this.lblUsersHint.Text = "Список пользователей системы (доступны только ФИО):";
            // 
            // lstUsers
            // 
            this.lstUsers.FormattingEnabled = true;
            this.lstUsers.ItemHeight = 15;
            this.lstUsers.Location = new System.Drawing.Point(20, 42);
            this.lstUsers.Name = "lstUsers";
            this.lstUsers.Size = new System.Drawing.Size(660, 94);
            this.lstUsers.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(600, 548);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(120, 34);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Выйти";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // ProfileForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(740, 600);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.gbUsers);
            this.Controls.Add(this.gbSubscription);
            this.Controls.Add(this.gbPersonal);
            this.Controls.Add(this.lblGreeting);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ProfileForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Профиль пользователя";
            this.gbPersonal.ResumeLayout(false);
            this.gbPersonal.PerformLayout();
            this.gbSubscription.ResumeLayout(false);
            this.gbSubscription.PerformLayout();
            this.gbUsers.ResumeLayout(false);
            this.gbUsers.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblGreeting;
        private System.Windows.Forms.GroupBox gbPersonal;
        private System.Windows.Forms.Label lblLoginCaption;
        private System.Windows.Forms.Label lblLoginValue;
        private System.Windows.Forms.Label lblNameCaption;
        private System.Windows.Forms.Label lblNameValue;
        private System.Windows.Forms.Label lblBirthCaption;
        private System.Windows.Forms.Label lblBirthValue;
        private System.Windows.Forms.Label lblAgeCaption;
        private System.Windows.Forms.Label lblAgeValue;
        private System.Windows.Forms.Label lblGenderCaption;
        private System.Windows.Forms.Label lblGenderValue;
        private System.Windows.Forms.Label lblFacultyCaption;
        private System.Windows.Forms.Label lblFacultyValue;
        private System.Windows.Forms.Label lblEmailCaption;
        private System.Windows.Forms.Label lblEmailValue;
        private System.Windows.Forms.GroupBox gbSubscription;
        private System.Windows.Forms.CheckBox chkSubscribe;
        private System.Windows.Forms.TextBox txtSubEmail;
        private System.Windows.Forms.Button btnSaveSub;
        private System.Windows.Forms.GroupBox gbUsers;
        private System.Windows.Forms.Label lblUsersHint;
        private System.Windows.Forms.ListBox lstUsers;
        private System.Windows.Forms.Button btnLogout;
    }
}