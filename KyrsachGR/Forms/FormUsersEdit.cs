using KyrsachGR.Scripts;
using System;
using System.Data;
using System.Windows.Forms;

namespace KyrsachGR
{
    public partial class FormUsersEdit : Form
    {
        private int currentUserId = 0;

        // Конструктор с ID
        public FormUsersEdit(int userId)
        {
            InitializeComponent();
            this.currentUserId = userId;

            TextChange.TextChangeEngDigits(txtLogin);
            TextChange.TextChangeEngDigits(txtPassword);

            // Заполняем ComboBox ролями сразу
            cmbRole.Items.Clear();
            cmbRole.Items.AddRange(new object[] { "Администратор", "Товаровед", "Продавец" });

            // ВЫЗЫВАЕМ ЗАГРУЗКУ ПРЯМО ЗДЕСЬ (самый надежный способ)
            LoadUserData();


        }

        // Пустой конструктор (на всякий случай)
        public FormUsersEdit()
        {
            InitializeComponent();
        }

        private void LoadUserData()
        {
            try
            {
                if (currentUserId <= 0) return;
                DataTable dt = DbManager.GetUserById(currentUserId);
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    txtLogin.Text = row["login"].ToString();
                    txtFullName.Text = row["full_name"].ToString();
                    txtEmail.Text = row["email"].ToString();
                    maskedTextBox1.Text = row["phone"].ToString();

                    // ПАРОЛЬ НЕ ВЫВОДИМ, ОСТАВЛЯЕМ ПУСТЫМ
                    txtPassword.Text = "";

                    // Устанавливаем роль
                    string role = row["role"].ToString();
                    if (cmbRole.Items.Contains(role))
                    {
                        cmbRole.SelectedItem = role;
                    }
                    else
                    {
                        cmbRole.SelectedIndex = 2; // seller
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (currentUserId == 0) return;
            if (txtLogin.Text.Length < 4 || txtLogin.Text.Length > 32)
            {
                MessageBox.Show("Логин должен быть от 4 до 32 символов!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtPassword.Text.Length > 0 && (txtPassword.Text.Length < 8 || txtPassword.Text.Length > 64))
            {
                MessageBox.Show("Пароль должен быть от 8 до 64 символов!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                // Передаем пустой пароль, если поле не заполнено (тогда DbManager не будет его менять)
                DbManager.UpdateUser(
                    currentUserId,
                    txtFullName.Text,
                    txtEmail.Text,
                    maskedTextBox1.Text,
                    txtLogin.Text,
                    txtPassword.Text.Trim(), // <-- Если пусто, пароль не изменится
                    cmbRole.SelectedItem?.ToString() ?? "seller"
                );

                MessageBox.Show("Данные пользователя сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}