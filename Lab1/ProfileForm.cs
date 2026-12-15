using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Lab1
{
    public partial class ProfileForm : Form
    {
        private readonly User _user;

        public ProfileForm(User user)
        {
            _user = user ?? throw new ArgumentNullException(nameof(user));
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            lblGreeting.Text = "Здравствуйте, " + _user.FullName + "!";
            ShowUserData();

            chkSubscribe.Checked = _user.Subscribe;
            txtSubEmail.Text = _user.Email;
            txtSubEmail.Enabled = chkSubscribe.Checked;

            LoadRegisteredUsers();   // <<< ВАРИАНТ 4
        }

        private void ShowUserData()
        {
            lblLoginValue.Text = _user.Login;
            lblNameValue.Text = _user.FullName;
            lblBirthValue.Text = _user.BirthDate.ToString("dd.MM.yyyy");
            lblAgeValue.Text = _user.Age + " " + YearsWord(_user.Age);
            lblGenderValue.Text = _user.Gender;
            lblFacultyValue.Text = _user.Faculty;
            lblEmailValue.Text = string.IsNullOrWhiteSpace(_user.Email) ? "—" : _user.Email;
        }

        /// <summary>
        /// ВАРИАНТ 4. Вывод списка всех зарегистрированных пользователей.
        /// Показывается ТОЛЬКО ФИО — остальные данные недоступны.
        /// </summary>
        private void LoadRegisteredUsers()
        {
            lstUsers.BeginUpdate();
            lstUsers.Items.Clear();

            foreach (User u in UserRepository.LoadAll())
                lstUsers.Items.Add(u.FullName);

            lstUsers.EndUpdate();
        }

        private static string YearsWord(int age)
        {
            int last = age % 100;
            if (last >= 11 && last <= 14) return "лет";
            switch (age % 10)
            {
                case 1: return "год";
                case 2:
                case 3:
                case 4: return "года";
                default: return "лет";
            }
        }

        private void chkSubscribe_CheckedChanged(object sender, EventArgs e)
        {
            txtSubEmail.Enabled = chkSubscribe.Checked;
        }

        private void btnSaveSub_Click(object sender, EventArgs e)
        {
            string email = txtSubEmail.Text.Trim();

            if (chkSubscribe.Checked && !IsValidEmail(email))
            {
                MessageBox.Show("Для оформления подписки укажите корректный e-mail.",
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubEmail.Focus();
                return;
            }

            if (email.Length > 0 && !IsValidEmail(email))
            {
                MessageBox.Show("Некорректный e-mail.",
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubEmail.Focus();
                return;
            }

            _user.Subscribe = chkSubscribe.Checked;
            if (email.Length > 0)
                _user.Email = email;

            UserRepository.Update(_user);
            ShowUserData();

            MessageBox.Show("Настройки подписки сохранены.", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();   // LoginForm снова покажется
        }

        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Contains(" ")) return false;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$");
        }
    }
}