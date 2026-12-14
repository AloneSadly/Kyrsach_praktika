using KyrsachGR.Scripts;
using System;
using System.Windows.Forms;
using KyrsachGR.Forms;

namespace KyrsachGR
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool isConnected = false;
            //ss
            while (!isConnected)
            {
                try
                {
                    string[] config = DbManager.GetCurrentConnectionStrings();
                    if (config.Length >= 5)
                    {
                        string server = config[0], port = config[1], db = config[2], user = config[3], pass = config[4];


                        if (DbManager.TestConnection(server, port, db, user, pass))
                        {
                            isConnected = true;
                            break; 
                        }

                        if (DbManager.TestServerConnection(server, port, user, pass))
                        {
                            var result = MessageBox.Show($"База данных '{db}' не найдена. Создать её?",
                                "Создание БД", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                            if (result == DialogResult.Yes)
                            {
                                DbManager.CreateDatabase(db); 
                                MessageBox.Show("База данных создана. Пожалуйста, восстановите таблицы из дампа (database_dump.sql).",
                                    "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                isConnected = true; 
                                break;
                            }
                        }
                    }
                }
                catch {  }

                MessageBox.Show("Не удалось подключиться к базе данных.\nНастройте параметры подключения.",
                    "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);

                using (var settingsForm = new ConnectionSettingsForm())
                {
                    if (settingsForm.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }
            }
            Application.ApplicationExit += new EventHandler(OnApplicationExit);
            Application.Run(new AuthForm());
        }

        private static void OnApplicationExit(object sender, EventArgs e)
        {
            DbManager.CreateAutoBackup("System (Auto)");
        }
    }
}