using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections.Generic;
using KyrsachGR.Scripts;
using MySql.Data.MySqlClient; 

namespace KyrsachGR.Forms
{
    public partial class AdminToolsForm : Form
    {
        private string currentUserLogin = "admin";
        private string backupFolder = Path.Combine(Application.StartupPath, "Backups");
        private string configFilePath = Path.Combine(Application.StartupPath, "db_config.txt");

        public AdminToolsForm()
        {
            InitializeComponent();
            if (!Directory.Exists(backupFolder)) Directory.CreateDirectory(backupFolder);

            LoadTablesList();
            LoadBackupsList();
            LoadCurrentSettings(); // Загружаем настройки при открытии
        }

        // --- ЗАГРУЗКА НАСТРОЕК ---
        private void LoadCurrentSettings()
        {
            // Если файла нет, ставим дефолтные значения
            if (!File.Exists(configFilePath))
            {
                txtServer.Text = "localhost";
                txtPort.Text = "3306";
                txtDatabase.Text = "Kyrsach2";
                txtUser.Text = "root";
                txtPass.Text = "";
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(configFilePath);
                if (lines.Length >= 5)
                {
                    txtServer.Text = lines[0];
                    txtPort.Text = lines[1];
                    txtDatabase.Text = lines[2];
                    txtUser.Text = lines[3];
                    txtPass.Text = lines[4];
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка чтения файла настроек: " + ex.Message); }
        }

        // --- СОХРАНЕНИЕ НАСТРОЕК ---
        private void btnSaveConfig_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServer.Text) || string.IsNullOrWhiteSpace(txtPort.Text) ||
                string.IsNullOrWhiteSpace(txtDatabase.Text) || string.IsNullOrWhiteSpace(txtUser.Text))
            {
                MessageBox.Show("Заполните все обязательные поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Сохраняем в файл
                DbManager.SaveConnectionSettings(txtServer.Text, txtPort.Text, txtDatabase.Text, txtUser.Text, txtPass.Text);
                MessageBox.Show("Настройки успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Обновляем список таблиц на случай смены БД
                LoadTablesList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- ПРОВЕРКА СОЕДИНЕНИЯ ---
        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            bool success = DbManager.TestConnection(txtServer.Text, txtPort.Text, txtDatabase.Text, txtUser.Text, txtPass.Text);

            if (success)
            {
                MessageBox.Show("Подключение успешно установлено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Не удалось подключиться к базе данных.\nПроверьте введенные данные и запущен ли сервер MySQL.",
                    "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- ОСТАЛЬНОЙ ФУНКЦИОНАЛ ---
        private void LoadTablesList()
        {
            try
            {
                List<string> tables = DbManager.GetDatabaseTables();
                cmbTables.DataSource = tables;
            }
            catch { }
        }

        private void LoadBackupsList()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Название файла");
            dt.Columns.Add("Дата создания");
            dt.Columns.Add("Размер (КБ)");

            if (Directory.Exists(backupFolder))
            {
                DirectoryInfo di = new DirectoryInfo(backupFolder);
                foreach (var file in di.GetFiles("*.sql"))
                {
                    dt.Rows.Add(file.Name, file.CreationTime.ToString("dd.MM.yyyy HH:mm"), (file.Length / 1024).ToString("F1"));
                }
            }
            dgvBackups.DataSource = dt;
        }

        private void btnCreateBackup_Click(object sender, EventArgs e)
        {
            try
            {
                DbManager.CreateAutoBackup(currentUserLogin);
                MessageBox.Show("Резервная копия успешно создана!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBackupsList();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка бэкапа: " + ex.Message); }
        }

        private void btnExportTable_Click(object sender, EventArgs e)
        {
            if (cmbTables.SelectedItem == null) return;
            string tableName = cmbTables.SelectedItem.ToString();

            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", FileName = $"{tableName}.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable dt = DbManager.GetAllTableData(tableName);
                    StringBuilder sb = new StringBuilder();

                    for (int i = 0; i < dt.Columns.Count; i++)
                        sb.Append(dt.Columns[i].ColumnName + (i < dt.Columns.Count - 1 ? ";" : ""));
                    sb.AppendLine();

                    foreach (DataRow row in dt.Rows)
                    {
                        for (int i = 0; i < dt.Columns.Count; i++)
                            sb.Append(row[i].ToString() + (i < dt.Columns.Count - 1 ? ";" : ""));
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Таблица экспортирована!", "Успех");
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
        // --- ВОССТАНОВЛЕНИЕ БАЗЫ ИЗ SQL ДАМПА ---
        private void btnRestoreDb_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "SQL Dumps (*.sql)|*.sql|All files (*.*)|*.*",
                Title = "Выберите SQL-файл для восстановления БД"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                DialogResult result = MessageBox.Show(
                    "ВНИМАНИЕ! Восстановление базы данных перезапишет существующие таблицы и данные.\n\nВы уверены, что хотите продолжить?",
                    "Подтверждение восстановления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        Cursor.Current = Cursors.WaitCursor;

                        // ФИКСИРОВАННОЕ ИМЯ БАЗЫ ДЛЯ ВОССТАНОВЛЕНИЯ
                        string targetDb = "db04";

                        // 1. Проверяем существует ли база данных
                        bool dbExists = DbManager.CheckDatabaseExists(targetDb);

                        // 2. Если базы нет — создаем её
                        if (!dbExists)
                        {
                            MessageBox.Show($"База данных '{targetDb}' не найдена. Сейчас она будет создана.", "Создание БД", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DbManager.CreateDatabase(targetDb);
                        }

                        // 3. Выполняем восстановление в базу db04
                        DbManager.RestoreDatabase(ofd.FileName, targetDb);

                        // 4. Обновляем файл конфигурации, чтобы программа в дальнейшем работала с восстановленной БД
                        DbManager.SaveConnectionSettings(txtServer.Text, txtPort.Text, targetDb, txtUser.Text, txtPass.Text);

                        LoadCurrentSettings(); // Обновляем текстбоксы на форме

                        MessageBox.Show($"База данных '{targetDb}' успешно восстановлена из дампа!",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadTablesList();
                        LoadBackupsList();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка восстановления:\n" + ex.Message,
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        Cursor.Current = Cursors.Default;
                    }
                }
            }
        }

        private void btnImportTable_Click(object sender, EventArgs e)
        {

                MessageBox.Show("В разработке...");
            
        }
    }
}