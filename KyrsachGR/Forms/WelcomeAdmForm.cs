using KyrsachGR.Forms;
using KyrsachGR.Scripts;
using System;
using System.Data;
using System.Windows.Forms;

namespace KyrsachGR
{
    public partial class WelcomeAdmForm : Form
    {
        private string currentLogin;

        // Измененный конструктор
        public WelcomeAdmForm(string login)
        {
            InitializeComponent();
            this.currentLogin = login;
            LoadUserData();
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
            // Запрашиваем подтверждение
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите выйти из учетной записи?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            // Если пользователь нажал "Да", то выходим
            if (result == DialogResult.Yes)
            {
                Application.Restart();
                Environment.Exit(0);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            AccountingForm acc = new AccountingForm();
            acc.ShowDialog();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            AllOrdersForm allOrders = new AllOrdersForm();
            allOrders.Show();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            ReferenceForm referenceForm = new ReferenceForm();
            referenceForm.ShowDialog();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            UsersForm usersForm = new UsersForm();
            usersForm.ShowDialog();
        }
        private void WelcomeAdmForm_FormClosed(object sender, FormClosedEventArgs e) { }
        private void button6_Click(object sender, EventArgs e)
        {
            AdminToolsForm toolsForm = new AdminToolsForm();
            toolsForm.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Перехватываем закрытие по крестику
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show(
                    "Вы уверены, что хотите закрыть программу?",
                    "Подтверждение выхода",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true; // Отменяем закрытие
                }
                else
                {
                    // Если нажали Да, вызываем выход
                    Application.Exit();
                }
            }
            base.OnFormClosing(e);
        }
    }
}