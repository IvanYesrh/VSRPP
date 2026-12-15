using System;
using System.Windows.Forms;

namespace Lab1
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (login.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User user = UserRepository.Authorize(login, password);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // Скрываем окно авторизации, открываем профиль модально
            Hide();
            using (var profile = new ProfileForm(user))
            {
                profile.ShowDialog(this);
            }

            // Возврат к окну авторизации
            txtPassword.Clear();
            Show();
            txtLogin.Focus();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var reg = new RegisterForm())
            {
                if (reg.ShowDialog(this) == DialogResult.OK)
                {
                    // после регистрации подставляем логин, чтобы не вводить вручную
                    txtLogin.Text = reg.RegisteredLogin;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }
    }
}