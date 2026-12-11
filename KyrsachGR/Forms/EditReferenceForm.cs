using KyrsachGR.Scripts;
using System;
using System.Windows.Forms;

namespace KyrsachGR.Forms
{
    /// <summary>
    /// Универсальная форма для редактирования существующей записи в справочнике.
    /// </summary>
    public partial class EditReferenceForm : Form
    {
        // Поля для хранения контекста (какую таблицу и какую запись мы меняем)
        private string tableName;
        private string idColumn;
        private int recordId;
        private string nameColumn;

        /// <summary>
        /// Конструктор формы. Принимает ID записи и ее текущее название.
        /// </summary>
        /// <param name="tableName">Имя таблицы в БД</param>
        /// <param name="idColumn">Имя колонки с ID (например, "country_id")</param>
        /// <param name="recordId">Уникальный ID записи, которую меняем</param>
        /// <param name="nameColumn">Имя колонки с названием (обычно "name")</param>
        /// <param name="currentName">Текущее название записи (для вывода в текстовое поле)</param>
        public EditReferenceForm(string tableName, string idColumn, int recordId, string nameColumn, string currentName)
        {
            InitializeComponent();

            // Сохраняем параметры в локальные переменные
            this.tableName = tableName;
            this.idColumn = idColumn;
            this.recordId = recordId;
            this.nameColumn = nameColumn;

            // Заполняем текстовое поле текущим названием из БД
            txtName.Text = currentName;

            // Подключаем валидацию ввода
            TextChange.TextChangeEdit(txtName);
        }

        /// <summary>
        /// Обработчик кнопки "Сохранить".
        /// Обновляет данные в БД на основе введенного текста.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. Валидация: проверяем, что пользователь не стер текст
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Вызов метода БД для обновления записи по её ID.
                // Метод UpdateReferenceItem также проверяет, нет ли конфликта имен (дубликата).
                DbManager.UpdateReferenceItem(tableName, idColumn, recordId, nameColumn, txtName.Text.Trim());

                // 3. Возвращаем результат "ОК" и закрываем форму
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                // 4. Выводим ошибку (например, если новое имя уже занято другой записью)
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик кнопки "Отмена". Закрывает форму без применения изменений.
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}