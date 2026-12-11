using KyrsachGR.Scripts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KyrsachGR
{
    public partial class AuthForm : Form
    {
        private CaptchaGenerator captchaGenerator = new CaptchaGenerator();
        private int failedAttempts = 0;
        private bool isPasswordVisible = false;
        // ============================================================
        // Формат: логин -> (пароль, роль)
        // ============================================================
        private readonly Dictionary<string, (string Password, string Role)> testUsers =
            new Dictionary<string, (string, string)>(StringComparer.OrdinalIgnoreCase)
        {
            { "admin",   ("admin123",   "1") } // 1 - Администратор
        };

        public AuthForm()
        {
            InitializeComponent();
            TextChange.TextChangeEng(txtLogin);
        }
        private void AuthForm_Load(object sender, EventArgs e)
        {
            try
            {
                txtPassword.PasswordChar = '*';
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Выберите логин!");
                return;
            }
            // Проверка капчи
            if (pbCaptcha.Visible)
            {
                if (txtCaptcha.Text.Trim().ToUpper() != captchaGenerator.Text)
                {
                    MessageBox.Show("Неверный код с картинки!");
                    RefreshCaptcha();
                    return;
                }
            }
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (login.Length < 4 || login.Length > 32)
            {
                MessageBox.Show("Логин должен быть от 4 до 32 символов!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (password.Length < 8 || password.Length > 64)
            {
                MessageBox.Show("Пароль должен быть от 8 до 64 символов!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // ============================================================
            // 1. СНАЧАЛА ПРОВЕРЯЕМ ХАРДКОД-ПОЛЬЗОВАТЕЛЕЙ
            // ============================================================
            if (testUsers.ContainsKey(login))
            {
                var testUser = testUsers[login];
                if (testUser.Password == password)
                {
                    // Успех через хардкод
                    OpenFormByRole(testUser.Role, login);
                    return;
                }
                else
                {
                    // Неверный пароль для тестового пользователя
                    HandleFailedLogin();
                    return;
                }
            }
            // ============================================================
            // 2. ЕСЛИ ЛОГИН НЕ НАЙДЕН В ХАРДКОДЕ - ИЩЕМ В БД
            // ============================================================
            try
            {
                string role = DbManager.Authenticate(login, password);

                if (role != null)
                {
                    OpenFormByRole(role, login);
                }
                else
                {
                    HandleFailedLogin();
                }
            }
            catch (Exception ex)
            {
                // Если БД недоступна, показываем понятное сообщение
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message);
            }
        }
        private void OpenFormByRole(string role, string login)
        {
            Form nextForm = null;
            // Приводим к нижнему регистру
            // и убираем пробелы на всякий случай
            string cleanRole = role.Trim().ToLower();

            switch (cleanRole)
            {
                case "1":
                case "admin":
                case "администратор":
                    nextForm = new WelcomeAdmForm(login);
                    break;
                case "2":
                case "manager":
                case "товаровед":
                    nextForm = new WelcomeMerchForm(login);
                    break;
                case "3":
                case "seller":
                case "user":
                case "продавец":
                    nextForm = new Order_create(login);
                    break;
                default:
                    MessageBox.Show($"Неизвестная роль: {role}. Обратитесь к администратору.");
                    return;
            }
            this.Hide();
            nextForm.ShowDialog();
            this.Close();
        }
        private void HandleFailedLogin()
        {
            failedAttempts++;
            MessageBox.Show($"Неверный логин или пароль. Попытка {failedAttempts}");
            if (failedAttempts == 1)
            {
                ShowCaptcha(true);
                RefreshCaptcha();
            }
            else if (failedAttempts >= 2)
            {
                BlockInterface();
            }
        }
        private void BlockInterface()
        {
            MessageBox.Show("Слишком много неудачных попыток. Подождите 10 секунд.");

            txtLogin.Enabled = false;
            txtPassword.Enabled = false;
            btnLogin.Enabled = false;
            btnExit.Enabled = false;
            txtCaptcha.Enabled = false;
            btnRefreshCaptcha.Enabled = false;

            timerBlock.Start();
        }
        private void timerBlock_Tick(object sender, EventArgs e)
        {
            timerBlock.Stop();

            txtLogin.Enabled = true;
            txtPassword.Enabled = true;
            btnLogin.Enabled = true;
            btnExit.Enabled = true;
            txtCaptcha.Enabled = true;
            btnRefreshCaptcha.Enabled = true;

            RefreshCaptcha();
        }
        private void ShowCaptcha(bool show)
        {
            panelCaptcha.Visible = show;
            txtCaptcha.Text = "";

            if (show)
            {
                btnLogin.Top = 390;
                btnExit.Top = 435;
            }
            else
            {
                btnLogin.Top = 315;
                btnExit.Top = 360;
            }
        }
        private void RefreshCaptcha()
        {
            pbCaptcha.Image = captchaGenerator.Generate(pbCaptcha.Width, pbCaptcha.Height);
            txtCaptcha.Text = "";
            txtCaptcha.Focus();
        }
        private void btnRefreshCaptcha_Click(object sender, EventArgs e)
        {
            RefreshCaptcha();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btnTogglePass_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;

            if (isPasswordVisible)
            {
                txtPassword.PasswordChar = '\0';
                btnTogglePass.Text = "🙈"; // Закрытый глаз
            }
            else
            {
                txtPassword.PasswordChar = '*';
                btnTogglePass.Text = "👁"; // Открытый глаз
            }
        }
    }
}