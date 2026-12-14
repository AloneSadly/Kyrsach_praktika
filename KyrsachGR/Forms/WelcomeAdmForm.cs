using KyrsachGR.Scripts;
using System;
using System.Data;
using System.Windows.Forms;
using KyrsachGR.Forms;

namespace KyrsachGR
{
    public partial class WelcomeAdmForm : Form
    {
        private string currentLogin;
        private IdleHelper idleHelper; // <--- НОВОЕ ПОЛЕ

        public WelcomeAdmForm(string login)
        {
            InitializeComponent();
            this.currentLogin = login;
            LoadUserData();

            // ИНИЦИАЛИЗАЦИЯ ТАЙМЕРА БЕЗДЕЙСТВИЯ
            idleHelper = new IdleHelper(this, LogoutDueToIdle);
        }

        /// <summary>
        /// Действие при истечении времени бездействия.
        /// </summary>
        private void LogoutDueToIdle()
        {
            MessageBox.Show("Вы были автоматически разлогинены из-за неактивности (более 30 секунд).",
                "Безопасность", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            // Перезапускаем приложение, чтобы вернуть на форму авторизации
            Application.Restart();
            Environment.Exit(0);
        }

        private void LoadUserData()
        {
            try
            {
                DataTable dt = DbManager.GetUserInfo(currentLogin);
                if (dt.Rows.Count > 0)
                {
                    string fullName = dt.Rows[0]["full_name"].ToString();
                    string phone = dt.Rows[0]["phone"].ToString();

                    label1.Text = $"Добро пожаловать,\n\"{FormatHelper.ShortenName(fullName)}\"!";
                    label3.Text = $"Номер телефона: {FormatHelper.MaskPhone(phone)}";
                }
                else
                {
                    label1.Text = $"Добро пожаловать,\n\"{currentLogin}\"!";
                    label3.Text = "Номер телефона: +7(999)-***-**-99";
                }
            }
            catch
            {
                label1.Text = $"Добро пожаловать,\n\"{currentLogin}\"!";
                label3.Text = "Номер телефона: +7(999)-***-**-99";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти из учетной записи?",
                "Подтверждение выхода", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Restart();
                Environment.Exit(0);
            }
        }

        // --- Кнопки переходов (оставляем как было) ---
        private void button3_Click(object sender, EventArgs e) { using (var acc = new AccountingForm()) acc.ShowDialog(); }
        private void button5_Click(object sender, EventArgs e) { using (var allOrders = new AllOrdersForm()) allOrders.Show(); }
        private void button4_Click(object sender, EventArgs e) { using (var referenceForm = new ReferenceForm()) referenceForm.ShowDialog(); }
        private void button1_Click(object sender, EventArgs e) { using (var usersForm = new UsersForm()) usersForm.ShowDialog(); }
        private void button6_Click(object sender, EventArgs e) { using (var toolsForm = new AdminToolsForm()) toolsForm.ShowDialog(); }

        private void WelcomeAdmForm_FormClosed(object sender, FormClosedEventArgs e) { }

        // ВАЖНО: При закрытии формы останавливаем таймер, чтобы не было утечек
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            idleHelper?.Stop();
            base.OnFormClosed(e);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите закрыть программу?",
                    "Подтверждение выхода", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No) e.Cancel = true;
                else Application.Exit();
            }
            base.OnFormClosing(e);
        }
    }
}