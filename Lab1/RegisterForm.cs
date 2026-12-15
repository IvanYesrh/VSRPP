using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Lab1
{
    public partial class RegisterForm : Form
    {
        /// <summary>Логин только что зарегистрированного пользователя.</summary>
        public string RegisteredLogin { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            dtpBirthDate.MaxDate = DateTime.Today;
            dtpBirthDate.Value = new DateTime(2005, 1, 1);
            rbMale.Checked = true;

            cmbFaculty.Items.Clear();
            cmbFaculty.Items.AddRange(new object[]
            {
                "ФЭиФ",
                "ФОЗОЖ",
                "ИФ",
                "БТФ",
                "ФДО"
            });
            cmbFaculty.SelectedIndex = -1;

            txtEmail.Enabled = false;
        }

        private void chkProvideEmail_CheckedChanged(object sender, EventArgs e)
        {
            txtEmail.Enabled = chkProvideEmail.Checked;
            if (!chkProvideEmail.Checked)
                txtEmail.Clear();
        }

        private void chkSubscribe_CheckedChanged(object sender, EventArgs e)
        {
            // подписка невозможна без e-mail
            if (chkSubscribe.Checked && !chkProvideEmail.Checked)
                chkProvideEmail.Checked = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string gender = rbFemale.Checked ? "Женский" : "Мужской";

            // --- проверка логина ---
            if (login.Length < 3)
            {
                ShowError("Логин должен содержать не менее 3 символов.", txtLogin);
                return;
            }
            if (!Regex.IsMatch(login, @"^[A-Za-z0-9_.\-]+$"))
            {
                ShowError("Логин может содержать только латинские буквы, цифры, символы '_', '.', '-'.", txtLogin);
                return;
            }
            if (UserRepository.LoginExists(login))
            {
                ShowError("Пользователь с таким логином уже зарегистрирован.", txtLogin);
                return;
            }

            // --- пароль ---
            if (password.Length < 4)
            {
                ShowError("Пароль должен содержать не менее 4 символов.", txtPassword);
                return;
            }
            if (password != confirm)
            {
                ShowError("Пароли не совпадают.", txtConfirm);
                return;
            }

            // --- ФИО ---
            if (fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length < 2)
            {
                ShowError("Введите ФИО полностью (минимум фамилию и имя).", txtFullName);
                return;
            }

            // --- дата рождения / возраст ---
            int age = CalculateAge(dtpBirthDate.Value);
            if (age < 14 || age > 100)
            {
                ShowError("Возраст должен быть от 14 до 100 лет.", dtpBirthDate);
                return;
            }

            // --- факультет ---
            if (cmbFaculty.SelectedIndex < 0)
            {
                ShowError("Выберите факультет.", cmbFaculty);
                return;
            }

            // --- email ---
            if (chkProvideEmail.Checked && !IsValidEmail(email))
            {
                ShowError("Введите корректный e-mail или снимите галочку «Указать e-mail».", txtEmail);
                return;
            }

            var user = new User
            {
                Login = login,
                Password = password,
                FullName = fullName,
                BirthDate = dtpBirthDate.Value.Date,
                Gender = gender,
                Faculty = cmbFaculty.SelectedItem.ToString(),
                Email = chkProvideEmail.Checked ? email : "",
                Subscribe = chkSubscribe.Checked
            };

            UserRepository.Register(user);

            RegisteredLogin = login;
            MessageBox.Show("Регистрация прошла успешно. Теперь войдите в систему.",
                "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private static int CalculateAge(DateTime birthDate)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }

        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Contains(" ")) return false;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$");
        }

        private void ShowError(string message, Control controlToFocus)
        {
            MessageBox.Show(message, "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            controlToFocus.Focus();
        }
    }
}