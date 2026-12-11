using KyrsachGR.Scripts;
using System;
using System.Windows.Forms;

namespace KyrsachGR
{
    public partial class FormUsersAdd : Form
    {
        public FormUsersAdd()
        {
            InitializeComponent();

            TextChange.TextChangeEngDigits(txtLogin);
            TextChange.TextChangeEngDigits(txtPassword);
        }

        private void FormUsersAdd_Load(object sender, EventArgs e)
        {
            cmbRole.Items.Clear();
            cmbRole.Items.AddRange(new object[] { "Администратор", "Товаровед", "Продавец" });
            cmbRole.SelectedIndex = 2; // По умолчанию seller

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Заполните логин, пароль и роль!");
                return;
            }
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
                DbManager.AddUser(
                    txtLogin.Text,
                    txtFullName.Text,
                    txtEmail.Text,
                    maskedTextBox1.Text,
                    txtPassword.Text,
                    cmbRole.SelectedItem.ToString()
                );

                MessageBox.Show("Сотрудник успешно добавлен!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}