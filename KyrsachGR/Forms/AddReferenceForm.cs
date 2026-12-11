using KyrsachGR.Scripts;
using System;
using System.Windows.Forms;

namespace KyrsachGR.Forms
{
    /// <summary>
    /// Универсальная форма для добавления новой записи в любой справочник.
    /// Используется для стран, материалов, категорий, цветов и шаблонов.
    /// </summary>
    public partial class AddReferenceForm : Form
    {
        // Имя таблицы в БД (например, "country", "material" и т.д.)
        private string tableName;

        // Имя колонки с названием (обычно всегда "name")
        private string nameColumn;

        /// <summary>
        /// Конструктор формы. Принимает параметры, чтобы форма была универсальной для всех справочников.
        /// </summary>
        /// <param name="tableName">Название таблицы в БД</param>
        /// <param name="nameColumn">Название колонки для записи текста</param>
        public AddReferenceForm(string tableName, string nameColumn)
        {
            InitializeComponent();
            this.tableName = tableName;
            this.nameColumn = nameColumn;

            // Подключаем валидацию: разрешаем вводить только буквы, пробелы и дефисы
            TextChange.TextChangeEdit(txtName);
        }

        /// <summary>
        /// Обработчик нажатия на кнопку "Добавить".
        /// Проверяет данные и вызывает метод добавления в DbManager.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 1. Валидация: проверяем, что поле не пустое
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Вызов метода БД для добавления новой записи.
                // Метод AddReferenceItem имеет встроенную проверку на дубликаты.
                DbManager.AddReferenceItem(tableName, nameColumn, txtName.Text.Trim());

                // 3. Если добавление успешно, возвращаем главной форме результат "ОК" и закрываем окно
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                // 4. Если произошла ошибка (например, такое название уже есть), показываем ее пользователю
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик кнопки "Отмена". 
        /// Просто закрывает форму без сохранения изменений.
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}