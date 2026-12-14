using KyrsachGR.Scripts;
using System;
using System.Data;
using System.Windows.Forms;

namespace KyrsachGR
{
    public partial class AuthForm : Form
    {
        private CaptchaGenerator captchaGenerator = new CaptchaGenerator();
        private int failedAttempts = 0;
        private bool isPasswordVisible = false;

        public AuthForm()
        {
            InitializeComponent();
        }

        private void AuthForm_Load(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '*';

            // ЗАГРУЗКА ПОЛЬЗОВАТЕЛЕЙ В COMBOBOX
            try
            {
                DataTable users = DbManager.GetUsersForLogin();
                if (users.Rows.Count > 0)
                {
                    cmbLogin.DataSource = users;
                    cmbLogin.DisplayMember = "full_name"; // Показываем ФИО
                    cmbLogin.ValueMember = "login";       // Внутри храним логин
                }
                else
                {
                    // Если БД пуста или недоступна, показываем хотя бы админа
                    cmbLogin.Items.Add("Администратор (admin)");
                }
            }
            catch
            {
                cmbLogin.Items.Add("Администратор (admin)");
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Проверка выбора логина
            if (cmbLogin.SelectedItem == null)
            {
                MessageBox.Show("Выберите учетную запись!");
                return;
            }

            // 2. Проверка капчи
            if (pbCaptcha.Visible)
            {
                if (txtCaptcha.Text.Trim().ToUpper() != captchaGenerator.Text)
                {
                    MessageBox.Show("Неверный код с картинки!");
                    RefreshCaptcha();
                    return;
                }
            }

            // Получаем логин из ComboBox (ValueMember) и пароль
            string login = cmbLogin.SelectedValue?.ToString();
            string password = txtPassword.Text;

            // Если в ComboBox был добавлен хардкод-элемент строкой (когда БД недоступна)
            if (login == null && cmbLogin.SelectedItem.ToString().Contains("admin"))
            {
                login = "admin";
            }

            // ============================================================
            // 3. ПРОВЕРКА ХАРДКОД-АДМИНИСТРАТОРА (admin/admin)
            // ============================================================
            if (login == "admin" && password == "admin")
            {
                OpenFormByRole("Администратор", login);
                return;
            }

            // ============================================================
            // 4. ПРОВЕРКА В БАЗЕ ДАННЫХ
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
                    // СТРОГОЕ СООБЩЕНИЕ ИЗ ТЗ
                    MessageBox.Show("Вы ввели неверный логин или пароль. Пожалуйста, проверьте ещё раз введенные данные",
                        "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    HandleFailedLogin();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message);
            }
        }

        private void OpenFormByRole(string role, string login)
        {
            Form nextForm = null;
            string cleanRole = role.Trim().ToLower();

            if (cleanRole.Contains("администратор") || cleanRole == "admin" || cleanRole == "1")
                nextForm = new WelcomeAdmForm(login);
            else if (cleanRole.Contains("товаровед") || cleanRole == "manager" || cleanRole == "2")
                nextForm = new WelcomeMerchForm(login);
            else if (cleanRole.Contains("продавец") || cleanRole == "seller" || cleanRole == "3")
                nextForm = new Order_create(login);
            else
            {
                MessageBox.Show($"Неизвестная роль: {role}.");
                return;
            }

            this.Hide();
            nextForm.ShowDialog();
            this.Close();
        }

        // --- ОСТАЛЬНЫЕ МЕТОДЫ (КАПЧА, БЛОКИРОВКА) ОСТАВЛЯЕМ БЕЗ ИЗМЕНЕНИЙ ---

        private void HandleFailedLogin()
        {
            failedAttempts++;
            // (Убрал первое сообщение, так как оно уже показывается выше в btnLogin_Click)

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

            cmbLogin.Enabled = false;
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
            cmbLogin.Enabled = true;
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
            btnLogin.Top = show ? 390 : 315;
            btnExit.Top = show ? 435 : 360;
        }

        private void RefreshCaptcha()
        {
            pbCaptcha.Image = captchaGenerator.Generate(pbCaptcha.Width, pbCaptcha.Height);
            txtCaptcha.Text = "";
            txtCaptcha.Focus();
        }

        private void btnRefreshCaptcha_Click(object sender, EventArgs e) { RefreshCaptcha(); }
        private void btnExit_Click(object sender, EventArgs e) { Application.Exit(); }

        private void btnTogglePass_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            txtPassword.PasswordChar = isPasswordVisible ? '\0' : '*';
            btnTogglePass.Text = isPasswordVisible ? "🙈" : "👁";
        }
    }
}