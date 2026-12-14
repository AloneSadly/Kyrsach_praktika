using KyrsachGR.Scripts;
using System;
using System.Data;
using System.Windows.Forms;
using KyrsachGR.Forms;

namespace KyrsachGR
{
    public partial class WelcomeMerchForm : Form
    {
        private string currentLogin;

        public WelcomeMerchForm(string login)
        {
            InitializeComponent();
            this.currentLogin = login;
        }

        private void WelcomeMerchForm_Load(object sender, EventArgs e)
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
                MessageBox.Show("Пользователь не найден в базе данных!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AccountingForm acc = new AccountingForm();
            acc.ShowDialog();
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

        private void button5_Click(object sender, EventArgs e)
        {
            AllOrdersForm allOrdersForm = new AllOrdersForm();
            allOrdersForm.Show();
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

        private void button3_Click(object sender, EventArgs e)
        {
            using (var form = new WriteOffForm(currentLogin))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // Можно обновить какие-то данные, если нужно
                }
            }
        }
    }
}