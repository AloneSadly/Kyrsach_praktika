using KyrsachGR.Scripts;
using System;
using System.Windows.Forms;

namespace KyrsachGR.Forms
{
    public partial class ConnectionSettingsForm : Form
    {
        public ConnectionSettingsForm()
        {
            InitializeComponent();

            // Загружаем текущие настройки при открытии формы
            string[] lines = DbManager.GetCurrentConnectionStrings();
            if (lines.Length >= 5)
            {
                txtServer.Text = lines[0];
                txtPort.Text = lines[1];
                txtDatabase.Text = lines[2];
                txtUser.Text = lines[3];
                txtPass.Text = lines[4];
            }
            else
            {
                txtServer.Text = "localhost";
                txtPort.Text = "3306";
                txtDatabase.Text = "Kyrsach2";
                txtUser.Text = "root";
                txtPass.Text = "";
            }
        }

        // Кнопка "Проверить"
        private void btnTest_Click(object sender, EventArgs e)
        {
            bool success = DbManager.TestConnection(txtServer.Text, txtPort.Text, txtDatabase.Text, txtUser.Text, txtPass.Text);
            if (success)
                MessageBox.Show("Подключение успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Не удалось подключиться. Проверьте данные.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Кнопка "Сохранить и войти"
        private void btnSaveAndConnect_Click(object sender, EventArgs e)
        {
            try
            {
                // Сохраняем настройки в файл
                DbManager.SaveConnectionSettings(txtServer.Text, txtPort.Text, txtDatabase.Text, txtUser.Text, txtPass.Text);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }
    }
}