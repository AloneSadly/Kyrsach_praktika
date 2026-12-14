using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using KyrsachGR.Scripts;

namespace KyrsachGR
{
    public class DbManager
    {
        // Значение по умолчанию (если файла конфигурации нет)
        private static string connStr = "server=localhost;port=3306;database=Kyrsach2;user=root;password=root;";

        // Статический конструктор, который вызовется при первом обращении к классу
        static DbManager()
        {
            LoadConnectionSettings();
        }

        // Метод чтения настроек из файла
        public static void LoadConnectionSettings()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "db_config.txt");
                if (File.Exists(path))
                {
                    // Формат файла: сервер;порт;база;юзер;пароль
                    string[] lines = File.ReadAllLines(path);
                    if (lines.Length >= 5)
                    {
                        connStr = $"server={lines[0]};port={lines[1]};database={lines[2]};user={lines[3]};password={lines[4]};";
                    }
                }
            }
            catch { /* Если файл битый, остаются настройки по умолчанию */ }
        }

        // Метод сохранения новых настроек
        public static void SaveConnectionSettings(string server, string port, string db, string user, string pass)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "db_config.txt");
            File.WriteAllLines(path, new string[] { server, port, db, user, pass });

            // Сразу применяем новые настройки
            connStr = $"server={server};port={port};database={db};user={user};password={pass};";
        }

        // Метод для проверки соединения (используется на форме)
        public static bool TestConnection(string server, string port, string db, string user, string pass)
        {
            string testStr = $"server={server};port={port};database={db};user={user};password={pass};";
            try
            {
                using (MySqlConnection conn = new MySqlConnection(testStr))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        public static string Authenticate(string login, string password)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"SELECT r.name 
                           FROM users u 
                           JOIN Role r ON u.Role_role = r.role_id 
                           WHERE u.login = @login AND u.pass = @pass";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@pass", FormatHelper.HashPassword(password));

                    object result = cmd.ExecuteScalar();
                    return result?.ToString();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка авторизации: " + ex.Message);
            }
        }
        public static DataTable GetOrders(int page, int pageSize, string searchText = "", string status = "", string sortOrder = "По дате", DateTime? filterDate = null)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = @"
    SELECT 
        r.receipts_id AS '№ Чека',
        r.sale_date AS 'Дата',
        u.full_name AS 'Продавец',
        r.customer_name AS 'Клиент',
        r.total_amount AS 'Сумма',
        r.status AS 'Статус'
    FROM receipts r
    LEFT JOIN users u ON r.seller_id = u.user_id
    WHERE 1=1 ";

                // ИЗМЕНЕНО: Поиск только по номеру заказа
                if (!string.IsNullOrEmpty(searchText))
                    sql += " AND CAST(r.receipts_id AS CHAR) LIKE @search ";

                // Фильтр по статусу
                if (!string.IsNullOrEmpty(status) && status != "Все")
                    sql += " AND r.status = @status ";

                if (filterDate.HasValue)
                    sql += " AND DATE(r.sale_date) >= DATE(@filterDate) ";

                switch (sortOrder)
                {
                    case "По сумме": sql += " ORDER BY r.total_amount DESC "; break;
                    case "По клиенту": sql += " ORDER BY r.customer_name ASC "; break;
                    default: sql += " ORDER BY r.sale_date DESC "; break;
                }

                sql += " LIMIT @offset, @pageSize";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");
                cmd.Parameters.AddWithValue("@status", status);
                if (filterDate.HasValue) cmd.Parameters.AddWithValue("@filterDate", filterDate.Value);

                cmd.Parameters.AddWithValue("@offset", (page - 1) * pageSize);
                cmd.Parameters.AddWithValue("@pageSize", pageSize);

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
        public static int GetOrdersCount(string searchText = "", string status = "", DateTime? filterDate = null)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "SELECT COUNT(*) FROM receipts r LEFT JOIN users u ON r.seller_id = u.user_id WHERE 1=1 ";

                    // ИЗМЕНЕНО: Поиск только по номеру заказа
                    if (!string.IsNullOrEmpty(searchText))
                        sql += " AND CAST(r.receipts_id AS CHAR) LIKE @search ";

                    if (!string.IsNullOrEmpty(status) && status != "Все")
                        sql += " AND r.status = @status ";

                    if (filterDate.HasValue)
                        sql += " AND DATE(r.sale_date) >= DATE(@filterDate) ";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");
                    cmd.Parameters.AddWithValue("@status", status);
                    if (filterDate.HasValue) cmd.Parameters.AddWithValue("@filterDate", filterDate.Value);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch { return 0; }
        }

        // НОВЫЙ МЕТОД ДЛЯ ОТЧЕТА (считает общее количество проданных единиц)
        public static int GetTotalItemsSold(DateTime start, DateTime end)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = @"SELECT IFNULL(SUM(ri.quantity), 0) 
                       FROM receipt_items ri 
                       JOIN receipts r ON ri.receipt_id = r.receipts_id 
                       WHERE r.sale_date BETWEEN @start AND @end";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", end);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public static DataTable GetOrderItems(int receiptId)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = @"
            SELECT 
                p.name AS 'Товар', 
                ri.quantity AS 'Кол-во', 
                ri.price_per_unit AS 'Цена', 
                (ri.quantity * ri.price_per_unit) AS 'Сумма'
            FROM receipt_items ri
            JOIN products p ON ri.product_id = p.id
            WHERE ri.receipt_id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", receiptId);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public static DataTable GetOrdersForReport(DateTime start, DateTime end)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = @"
            SELECT 
                r.receipts_id AS '№ Чека',
                r.sale_date AS 'Дата',
                u.full_name AS 'Продавец',
                r.customer_name AS 'Клиент',
                r.total_amount AS 'Сумма'
            FROM receipts r
            LEFT JOIN users u ON r.seller_id = u.user_id
            WHERE r.sale_date BETWEEN @start AND @end
            ORDER BY r.sale_date";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", end);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        
        public static DataTable GetReferenceData(string tableName, string nameColumn, string idColumn, string searchText = "")
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string[] allowedTables = { "categories", "material", "color", "pattern", "country" };
                    if (Array.IndexOf(allowedTables, tableName) < 0)
                        throw new Exception("Недопустимая таблица");

                    string sql = $"SELECT {idColumn}, {nameColumn} FROM {tableName}";

                    if (!string.IsNullOrEmpty(searchText))
                        sql += $" WHERE {nameColumn} LIKE @search";

                    sql += " ORDER BY " + nameColumn;

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    if (!string.IsNullOrEmpty(searchText))
                        cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки {tableName}: " + ex.Message);
            }
        }
        public static void AddReferenceItem(string tableName, string nameColumn, string nameValue)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string checkSql = $"SELECT COUNT(*) FROM {tableName} WHERE {nameColumn} = @name";
                    MySqlCommand checkCmd = new MySqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@name", nameValue);
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        throw new Exception("Запись с таким названием уже существует!");

                    string sql = $"INSERT INTO {tableName} ({nameColumn}) VALUES (@name)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", nameValue);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { throw new Exception("Ошибка: " + ex.Message); }
        }
        public static void UpdateReferenceItem(string tableName, string idColumn, int id, string nameColumn, string nameValue)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string checkSql = $"SELECT COUNT(*) FROM {tableName} WHERE {nameColumn} = @name AND {idColumn} != @id";
                    MySqlCommand checkCmd = new MySqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@name", nameValue);
                    checkCmd.Parameters.AddWithValue("@id", id);
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        throw new Exception("Запись с таким названием уже существует!");

                    string sql = $"UPDATE {tableName} SET {nameColumn} = @name WHERE {idColumn} = @id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", nameValue);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { throw new Exception("Ошибка: " + ex.Message); }
        }
        public static void DeleteReferenceItem(string tableName, string idColumn, int id)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = $"DELETE FROM {tableName} WHERE {idColumn} = @id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка удаления: " + ex.Message);
            }
        }
        public static DataTable GetUsers(string searchText = "", string role = "")
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"SELECT u.user_id, u.full_name, u.email, u.phone, u.login, u.pass, r.name AS role 
                           FROM users u 
                           LEFT JOIN Role r ON u.Role_role = r.role_id 
                           WHERE 1=1 ";

                    if (!string.IsNullOrEmpty(searchText))
                        sql += " AND u.full_name LIKE @search ";

                    if (!string.IsNullOrEmpty(role) && role != "Все")
                        sql += " AND r.name = @role ";

                    sql += " ORDER BY u.user_id";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    if (!string.IsNullOrEmpty(searchText))
                        cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");
                    if (!string.IsNullOrEmpty(role) && role != "Все")
                        cmd.Parameters.AddWithValue("@role", role);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка загрузки пользователей: " + ex.Message);
            }
        }
        public static DataTable GetUsersForLogin()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    // Получаем ФИО и Логин, сортируем по ФИО
                    string sql = "SELECT full_name, login FROM users ORDER BY full_name";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch { return new DataTable(); } //s
        }
        // Получить ID пользователя по логину (для записи в акт списания)
        public static int GetUserIdByLogin(string login)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT user_id FROM users WHERE login = @login LIMIT 1";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@login", login);
                object res = cmd.ExecuteScalar();
                return res != null ? Convert.ToInt32(res) : 0;
            }
        }

        // Сохранить запись о списании и обновить остаток
        public static void AddWriteOff(int userId, int productId, int quantity, decimal totalAmount, string reason)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // 1. Добавляем запись в историю списаний
                    string sql = @"INSERT INTO write_offs (user_id, product_id, quantity, total_amount, reason) 
                                   VALUES (@uid, @pid, @qty, @total, @reason)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn, trans);
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@pid", productId);
                    cmd.Parameters.AddWithValue("@qty", quantity);
                    cmd.Parameters.AddWithValue("@total", totalAmount);
                    cmd.Parameters.AddWithValue("@reason", reason);
                    cmd.ExecuteNonQuery();

                    // 2. Уменьшаем остаток на складе
                    string sqlUpdate = "UPDATE products SET stock_quantity = stock_quantity - @qty WHERE id = @pid";
                    MySqlCommand cmdUpd = new MySqlCommand(sqlUpdate, conn, trans);
                    cmdUpd.Parameters.AddWithValue("@qty", quantity);
                    cmdUpd.Parameters.AddWithValue("@pid", productId);
                    cmdUpd.ExecuteNonQuery();

                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }
        public static void DeleteUser(int userId)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "DELETE FROM users WHERE user_id = @id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка удаления пользователя: " + ex.Message);
            }
        }
        public static DataTable GetCategories()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT categ_id, name FROM categories", conn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public static void AddUser(string login, string fullName, string email, string phone, string pass, string role)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    // ПРОВЕРКА НА ДУБЛИКАТ (Логин, Email, Телефон)
                    string checkSql = "SELECT COUNT(*) FROM users WHERE email = @email OR phone = @phone OR login = @login";
                    MySqlCommand checkCmd = new MySqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@email", email);
                    checkCmd.Parameters.AddWithValue("@phone", phone);
                    checkCmd.Parameters.AddWithValue("@login", login);

                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        throw new Exception("Пользователь с таким Логином, Email или номером телефона уже существует!");

                    int roleId = GetRoleIdByName(role);

                    string sql = @"INSERT INTO users (login, full_name, email, phone, pass, Role_role) 
                           VALUES (@login, @fio, @email, @phone, @pass, @role_id)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@fio", fullName);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@pass", FormatHelper.HashPassword(pass));
                    cmd.Parameters.AddWithValue("@role_id", roleId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { throw new Exception("Ошибка: " + ex.Message); }
        }

        public static void UpdateUser(int userId, string fullName, string email, string phone, string login, string newPassword, string role)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    // ПРОВЕРКА НА ДУБЛИКАТ ПРИ ИЗМЕНЕНИИ (исключая текущего пользователя)
                    string checkSql = "SELECT COUNT(*) FROM users WHERE (email = @email OR phone = @phone OR login = @login) AND user_id != @id";
                    MySqlCommand checkCmd = new MySqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@email", email);
                    checkCmd.Parameters.AddWithValue("@phone", phone);
                    checkCmd.Parameters.AddWithValue("@login", login);
                    checkCmd.Parameters.AddWithValue("@id", userId);

                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        throw new Exception("Пользователь с таким Логином, Email или номером телефона уже существует!");

                    int roleId = GetRoleIdByName(role);

                    string sql;
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.Connection = conn;

                    if (string.IsNullOrWhiteSpace(newPassword))
                    {
                        sql = @"UPDATE users SET 
                                full_name = @fio, email = @email, phone = @phone, login = @login, 
                                Role_role = @role_id 
                               WHERE user_id = @id";
                    }
                    else
                    {
                        sql = @"UPDATE users SET 
                                full_name = @fio, email = @email, phone = @phone, login = @login, 
                                pass = @pass, Role_role = @role_id 
                               WHERE user_id = @id";
                        cmd.Parameters.AddWithValue("@pass", FormatHelper.HashPassword(newPassword));
                    }

                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("@fio", fullName);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@role_id", roleId);
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { throw new Exception("Ошибка: " + ex.Message); }
        }
        // Вспомогательный метод для получения ID роли (1, 2, 3) по ее названию
        private static int GetRoleIdByName(string roleName)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT role_id FROM Role WHERE name = @name LIMIT 1";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", roleName);
                object result = cmd.ExecuteScalar();
                if (result != null) return Convert.ToInt32(result);
                return 3; 
            }
        }
        public static int CreateReceipt(DateTime date, decimal total, int sellerId, string custName, string custPhone, DataTable items)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    MySqlTransaction transaction = conn.BeginTransaction();
                    try
                    {
                        string sqlReceipt = @"INSERT INTO receipts (sale_date, total_amount, seller_id, customer_name, customer_phone, status) 
                                      VALUES (@date, @total, @seller, @name, @phone, 'в сборке');";
                        MySqlCommand cmd1 = new MySqlCommand(sqlReceipt, conn, transaction);
                        cmd1.Parameters.AddWithValue("@date", date);
                        cmd1.Parameters.AddWithValue("@total", total);
                        cmd1.Parameters.AddWithValue("@seller", sellerId);
                        cmd1.Parameters.AddWithValue("@name", custName);
                        cmd1.Parameters.AddWithValue("@phone", custPhone);

                        // 1. Выполняем запрос на добавление
                        cmd1.ExecuteNonQuery();

                        // 2. Берем ID напрямую из свойства команды (самый надежный способ)
                        int receiptId = (int)cmd1.LastInsertedId;

                        foreach (DataRow row in items.Rows)
                        {
                            int prodId = Convert.ToInt32(row["id"]);
                            int qty = Convert.ToInt32(row["quantity"]);
                            decimal price = Convert.ToDecimal(row["price"]);

                            string sqlItem = "INSERT INTO receipt_items (receipt_id, product_id, quantity, price_per_unit) VALUES (@rid, @pid, @qty, @price)";
                            MySqlCommand cmdItem = new MySqlCommand(sqlItem, conn, transaction);
                            cmdItem.Parameters.AddWithValue("@rid", receiptId);
                            cmdItem.Parameters.AddWithValue("@pid", prodId);
                            cmdItem.Parameters.AddWithValue("@qty", qty);
                            cmdItem.Parameters.AddWithValue("@price", price);
                            cmdItem.ExecuteNonQuery();

                            string sqlStock = "UPDATE products SET stock_quantity = stock_quantity - @qty WHERE id = @pid";
                            MySqlCommand cmdStock = new MySqlCommand(sqlStock, conn, transaction);
                            cmdStock.Parameters.AddWithValue("@qty", qty);
                            cmdStock.Parameters.AddWithValue("@pid", prodId);
                            cmdStock.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return receiptId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Ошибка создания заказа: " + ex.Message); }
        }
        public static DataTable GetProducts(int page, int pageSize, string searchText = "",
        string status = "", string sortOrder = "Без сортировки", int categoryId = 0)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"
                SELECT 
                    p.id, 
                    p.name, 
                    p.article, 
                    p.manufacturer, 
                    p.width, 
                    p.length, 
                    p.description,
                    p.price, 
                    p.stock_quantity, 
                    p.image_path,
                    c.name AS color, 
                    cnt.name AS country,
                    cat.name AS category,
                    m.name AS material,
                    pat.name AS pattern
                FROM products p
                LEFT JOIN color c ON p.color_color_id = c.color_id
                LEFT JOIN country cnt ON p.country_country_id = cnt.country_id
                LEFT JOIN categories cat ON p.category_id = cat.categ_id
                LEFT JOIN material m ON p.material_material_id = m.material_id
                LEFT JOIN pattern pat ON p.pattern_pattern_id = pat.pattern_id
                WHERE 1=1 ";

                    if (!string.IsNullOrEmpty(searchText))
                        sql += " AND p.name LIKE @search ";

                    if (status == "В наличии") sql += " AND p.stock_quantity > 0 ";
                    else if (status == "Нет в наличии") sql += " AND p.stock_quantity = 0 ";

                    if (categoryId > 0) sql += " AND p.category_id = @catId ";

                    switch (sortOrder)
                    {
                        case "По цене (возр.)": sql += " ORDER BY p.price ASC "; break;
                        case "По цене (убыв.)": sql += " ORDER BY p.price DESC "; break;
                        default: sql += " ORDER BY p.id ASC "; break;
                    }

                    sql += " LIMIT @offset, @pageSize";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    if (!string.IsNullOrEmpty(searchText)) cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");
                    if (categoryId > 0) cmd.Parameters.AddWithValue("@catId", categoryId);
                    cmd.Parameters.AddWithValue("@offset", (page - 1) * pageSize);
                    cmd.Parameters.AddWithValue("@pageSize", pageSize);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex) { throw new Exception("Ошибка загрузки товаров: " + ex.Message); }
        }
        public static int GetProductsCount(string searchText = "", string status = "")
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "SELECT COUNT(*) FROM products p WHERE 1=1 ";

                    if (!string.IsNullOrEmpty(searchText))
                        sql += " AND p.name LIKE @search ";
                    if (status == "В наличии")
                        sql += " AND p.stock_quantity > 0 ";
                    else if (status == "Нет в наличии")
                        sql += " AND p.stock_quantity = 0 ";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    if (!string.IsNullOrEmpty(searchText))
                        cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch { return 0; }
        }
        public static DataTable GetProductById(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT * FROM products WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public static void UpdateProduct(int id, string name, string desc, string article, string manufacturer,
    decimal width, decimal length, decimal price, int stock, int categoryId, int materialId, int colorId, int countryId, int patternId, byte[] imageData)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM products WHERE name = @name AND id != @id";
                    MySqlCommand checkCmd = new MySqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@name", name);
                    checkCmd.Parameters.AddWithValue("@id", id);
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        throw new Exception("Товар с таким названием уже существует в базе данных!");

                    string sql = @"UPDATE products SET 
        name=@name, description=@desc, article=@art, manufacturer=@man, 
        width=@w, length=@l, price=@price, stock_quantity=@stock, 
        category_id=@cat, material_material_id=@mat, 
        color_color_id=@col, country_country_id=@cnt, pattern_pattern_id=@pat,
        image_path=@img /* <-- ДОБАВЛЕНО */
        WHERE id=@id";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@desc", desc);
                    cmd.Parameters.AddWithValue("@art", article);
                    cmd.Parameters.AddWithValue("@man", manufacturer);
                    cmd.Parameters.AddWithValue("@w", width);
                    cmd.Parameters.AddWithValue("@l", length);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@stock", stock);
                    cmd.Parameters.AddWithValue("@cat", categoryId);
                    cmd.Parameters.AddWithValue("@mat", materialId);
                    cmd.Parameters.AddWithValue("@col", colorId);
                    cmd.Parameters.AddWithValue("@cnt", countryId);
                    cmd.Parameters.AddWithValue("@pat", patternId);
                    cmd.Parameters.AddWithValue("@id", id);

                    // Если картинка есть - сохраняем байты, если нет (null) - сохраняем DBNull
                    cmd.Parameters.AddWithValue("@img", (object)imageData ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { throw new Exception("Ошибка обновления товара: " + ex.Message); }
        }
        public static void AddProduct(string name, string desc, string article, string manufacturer,
    decimal width, decimal length, decimal price, int stock, int categoryId, int materialId,
    int colorId, int countryId, int patternId, byte[] imageData)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string checkSql = "SELECT COUNT(*) FROM products WHERE name = @name";
                    MySqlCommand checkCmd = new MySqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@name", name);
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        throw new Exception("Товар с таким названием уже существует в базе данных!");

                    string sql = @"INSERT INTO products (name, description, article, manufacturer, width, length, price, stock_quantity, category_id, material_material_id, color_color_id, country_country_id, pattern_pattern_id, image_path) 
                           VALUES (@name, @desc, @art, @man, @w, @l, @price, @stock, @cat, @mat, @col, @cnt, @pat, @img)";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@desc", desc);
                    cmd.Parameters.AddWithValue("@art", article);
                    cmd.Parameters.AddWithValue("@man", manufacturer);
                    cmd.Parameters.AddWithValue("@w", width);
                    cmd.Parameters.AddWithValue("@l", length);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@stock", stock);
                    cmd.Parameters.AddWithValue("@cat", categoryId);
                    cmd.Parameters.AddWithValue("@mat", materialId);
                    cmd.Parameters.AddWithValue("@col", colorId);
                    cmd.Parameters.AddWithValue("@cnt", countryId);
                    cmd.Parameters.AddWithValue("@pat", patternId);

                    cmd.Parameters.AddWithValue("@img", (object)imageData ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { throw new Exception("Ошибка добавления товара: " + ex.Message); }
        }
        public static DataTable GetCountries()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT country_id, name FROM country", conn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public static DataTable GetMaterials()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT material_id, name FROM material", conn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public static DataTable GetColors()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT color_id, name FROM color", conn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public static DataTable GetPatterns()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT pattern_id, name FROM pattern", conn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public static DataTable GetUserInfo(string login)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT full_name, phone FROM users WHERE login = @login";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@login", login);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public static DataTable GetUserById(int userId)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = @"SELECT u.user_id, u.full_name, u.email, u.phone, u.login, u.pass, r.name AS role 
                               FROM users u 
                               LEFT JOIN Role r ON u.Role_role = r.role_id 
                               WHERE u.user_id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", userId);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public static void DeleteProduct(int productId)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string sql = "DELETE FROM products WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", productId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка удаления товара: " + ex.Message);
            }
        }
        // Получить список всех таблиц в БД
        public static List<string> GetDatabaseTables()
        {
            List<string> tables = new List<string>();
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("SHOW TABLES", conn);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tables.Add(reader.GetString(0));
                    }
                }
            }
            return tables;
        }

        // Метод для получения ВСЕХ данных из таблицы (для экспорта и бэкапа)
        public static DataTable GetAllTableData(string tableName)
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();
                string sql = $"SELECT * FROM `{tableName}`"; // Используем обратные кавычки на всякий случай
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        // Автоматический бэкап (создает настоящий SQL-дамп)
        public static void CreateAutoBackup(string userLogin)
        {
            try
            {
                string backupFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
                if (!Directory.Exists(backupFolder)) Directory.CreateDirectory(backupFolder);

                string timestamp = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");
                string filePath = Path.Combine(backupFolder, $"backup_{timestamp}.sql");

                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("SET FOREIGN_KEY_CHECKS=0;");

                    List<string> tables = GetDatabaseTables();
                    foreach (string table in tables)
                    {
                        // 1. Структура
                        string createSql = "";
                        using (MySqlCommand cmd = new MySqlCommand($"SHOW CREATE TABLE `{table}`", conn))
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) createSql = reader.GetString(1);
                        }
                        sb.AppendLine($"DROP TABLE IF EXISTS `{table}`;");
                        sb.AppendLine(createSql + ";");

                        // 2. Данные
                        DataTable dt = GetAllTableData(table);
                        foreach (DataRow row in dt.Rows)
                        {
                            sb.Append($"INSERT INTO `{table}` VALUES (");
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                if (row[i] == DBNull.Value)
                                    sb.Append("NULL");
                                else if (row[i] is byte[])
                                    sb.Append("NULL"); // Картинки (BLOB) пропускаем
                                else if (row[i] is DateTime)
                                    sb.Append($"'{((DateTime)row[i]).ToString("yyyy-MM-dd HH:mm:ss")}'");
                                else if (row[i] is string)
                                {
                                    // ИСПОЛЬЗУЕМ ВСТРОЕННУЮ ФУНКЦИЮ ЭКРАНИРОВАНИЯ MYSQL
                                    string safeString = MySqlHelper.EscapeString(row[i].ToString());
                                    sb.Append($"'{safeString}'");
                                }
                                else
                                    sb.Append(row[i].ToString().Replace(",", "."));

                                if (i < dt.Columns.Count - 1) sb.Append(", ");
                            }
                            sb.AppendLine(");");
                        }
                        sb.AppendLine();
                    }
                    sb.AppendLine("SET FOREIGN_KEY_CHECKS=1;");

                    // ВАЖНО: Сохраняем без BOM (false), чтобы MySQL не ругался на первый символ
                    File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(false));
                }
            }
            catch { }
        }
        // 1. Метод проверки: существует ли база данных
        public static bool CheckDatabaseExists(string dbName)
        {
            try
            {
                var builder = new MySqlConnectionStringBuilder(connStr);
                // Подключаемся к серверу БЕЗ указания базы
                string serverConnStr = $"server={builder.Server};port={builder.Port};user={builder.UserID};password={builder.Password};";

                using (MySqlConnection conn = new MySqlConnection(serverConnStr))
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand($"SELECT SCHEMA_NAME FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = '{dbName}'", conn);
                    return cmd.ExecuteScalar() != null;
                }
            }
            catch { return false; }
        }

        // 2. Метод создания базы данных
        public static void CreateDatabase(string dbName)
        {
            var builder = new MySqlConnectionStringBuilder(connStr);
            string serverConnStr = $"server={builder.Server};port={builder.Port};user={builder.UserID};password={builder.Password};";

            using (MySqlConnection conn = new MySqlConnection(serverConnStr))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand($"CREATE DATABASE IF NOT EXISTS `{dbName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;", conn);
                cmd.ExecuteNonQuery();
            }
        }

        // 3. Обновленный метод восстановления (теперь принимает имя базы)
        public static void RestoreDatabase(string filePath, string targetDbName)
        {
            try
            {
                var builder = new MySqlConnectionStringBuilder(connStr);
                // Подключаемся СТРОГО к нужной базе (db04), чтобы скрипт выполнился в ней
                string restoreConnStr = $"server={builder.Server};port={builder.Port};user={builder.UserID};password={builder.Password};database={targetDbName};";

                using (MySqlConnection conn = new MySqlConnection(restoreConnStr))
                {
                    conn.Open();
                    MySqlCommand setCharset = new MySqlCommand("SET NAMES utf8mb4;", conn);
                    setCharset.ExecuteNonQuery();

                    string scriptText = File.ReadAllText(filePath, Encoding.UTF8);
                    MySqlScript script = new MySqlScript(conn, scriptText);
                    script.Execute();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка при восстановлении БД: " + ex.Message);
            }
        }
        // Новый метод для получения текущих настроек в виде массива строк
        public static string[] GetCurrentConnectionStrings()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "db_config.txt");
                if (File.Exists(path))
                    return File.ReadAllLines(path);
            }
            catch { }
            return new string[0];
        }

        // Проверка подключения только к серверу (без указания БД)
        public static bool TestServerConnection(string server, string port, string user, string pass)
        {
            string testStr = $"server={server};port={port};user={user};password={pass};";
            try
            {
                using (MySqlConnection conn = new MySqlConnection(testStr))
                {
                    conn.Open();
                    return true;
                }
            }
            catch { return false; }
        }
    }
}