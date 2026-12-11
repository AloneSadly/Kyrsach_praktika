using KyrsachGR.Scripts;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace KyrsachGR
{
    public partial class AccountingForm : Form
    {
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalPages = 0;

        private ContextMenuStrip contextMenu;
        private ToolStripMenuItem deleteMenuItem;

        public AccountingForm()
        {
            InitializeComponent();
            SetupContextMenu();
            TextChange.TextChangeEdit(textBox2);
        }

        private void AccountingForm_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.RowTemplate.Height = 110; // Высота под фото
            dataGridView1.CellFormatting += DataGridView1_CellFormatting;
            dataGridView1.CellToolTipTextNeeded += DataGridView1_CellToolTipTextNeeded; // Подключаем всплывающие подсказки
            dataGridView1.ColumnHeadersHeight = 35;

            // Настраиваем ComboBox сортировки в соответствии с SQL-запросом в DbManager
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[] { "Без сортировки", "По цене (возр.)", "По цене (убыв.)" });
            comboBox1.SelectedIndex = 0;

            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(new object[] { "Все", "В наличии", "Нет в наличии" });
            comboBox2.SelectedIndex = 0;

            LoadProducts();
        }

        private void SetupContextMenu()
        {
            contextMenu = new ContextMenuStrip();
            deleteMenuItem = new ToolStripMenuItem("Удалить товар");
            deleteMenuItem.Click += DeleteMenuItem_Click;
            contextMenu.Items.Add(deleteMenuItem);

            dataGridView1.ContextMenuStrip = contextMenu;
        }

        private void DeleteMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            int productId = Convert.ToInt32(row.Cells["id"].Value);
            string productName = row.Cells["name"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить товар '{productName}'?\nЭто действие нельзя отменить.",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DbManager.DeleteProduct(productId);
                    MessageBox.Show("Товар успешно удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("foreign key"))
                        MessageBox.Show("Невозможно удалить товар, так как он присутствует в оформленных заказах (чеках)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                        MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadProducts()
        {
            try
            {
                string search = textBox2.Text.Trim();
                string status = comboBox2.SelectedItem?.ToString() ?? "Все";
                string sort = comboBox1.SelectedItem?.ToString() ?? "Без сортировки";

                int totalRecords = DbManager.GetProductsCount(search, status);
                totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                if (totalPages < 1) totalPages = 1;
                if (currentPage > totalPages) currentPage = totalPages;

                // Получаем данные (убедись, что DbManager.GetProducts содержит JOIN'ы для material и pattern)
                DataTable dt = DbManager.GetProducts(currentPage, pageSize, search, status, sort);
                dataGridView1.DataSource = dt;

                // ==========================================
                // НАСТРОЙКА КОЛОНКИ С ФОТО
                // ==========================================
                if (dataGridView1.Columns["image_path"] != null)
                    dataGridView1.Columns["image_path"].Visible = false;

                if (dataGridView1.Columns["PhotoColumn"] == null)
                {
                    DataGridViewImageColumn photoCol = new DataGridViewImageColumn();
                    photoCol.Name = "PhotoColumn";
                    photoCol.HeaderText = "Фото";
                    photoCol.DataPropertyName = "image_path";
                    photoCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    photoCol.Width = 100; // Фиксированная ширина фото
                    photoCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dataGridView1.Columns.Insert(0, photoCol);
                }

                // ==========================================
                // СКРЫВАЕМ ТЕХНИЧЕСКИЕ И ДЛИННЫЕ КОЛОНКИ
                // ==========================================
                if (dataGridView1.Columns["id"] != null) dataGridView1.Columns["id"].Visible = false;
                if (dataGridView1.Columns["color_color_id"] != null) dataGridView1.Columns["color_color_id"].Visible = false;
                if (dataGridView1.Columns["country_country_id"] != null) dataGridView1.Columns["country_country_id"].Visible = false;

                // Описание и рисунок скрываем в таблице, они будут показываться при наведении мыши
                if (dataGridView1.Columns["description"] != null) dataGridView1.Columns["description"].Visible = false;
                if (dataGridView1.Columns["pattern"] != null) dataGridView1.Columns["pattern"].Visible = false;

                // ==========================================
                // НАСТРАИВАЕМ ЗАГОЛОВКИ И ШИРИНУ (ВЕСА)
                // ==========================================
                SetHeaderAndWeight("name", "Название", 110);
                SetHeaderAndWeight("article", "Артикул", 75);
                SetHeaderAndWeight("manufacturer", "Производитель", 90);
                SetHeaderAndWeight("category", "Категория", 80); // Теперь она видима!
                SetHeaderAndWeight("material", "Материал", 80);
                SetHeaderAndWeight("width", "Ширина", 60);
                SetHeaderAndWeight("length", "Длина", 60);
                SetHeaderAndWeight("color", "Цвет", 70);
                SetHeaderAndWeight("country", "Страна", 70);
                SetHeaderAndWeight("price", "Цена", 70);
                SetHeaderAndWeight("stock_quantity", "Остаток", 60);

                ApplyConditionalFormatting();
                UpdatePagination();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Вспомогательный метод для установки заголовка и ширины
        private void SetHeaderAndWeight(string col, string header, int weight)
        {
            if (dataGridView1.Columns[col] != null)
            {
                dataGridView1.Columns[col].HeaderText = header;
                dataGridView1.Columns[col].FillWeight = weight;
            }
        }

        private void DataGridView1_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var descCell = dataGridView1.Rows[e.RowIndex].Cells["description"];
                var patternCell = dataGridView1.Rows[e.RowIndex].Cells["pattern"];

                string desc = descCell?.Value?.ToString() ?? "";
                string pattern = patternCell?.Value?.ToString() ?? "";

                if (!string.IsNullOrEmpty(desc) || !string.IsNullOrEmpty(pattern))
                {
                    e.ToolTipText = $"Рисунок: {pattern}\n\nОписание:\n{desc}";
                }
            }
        }

        private void UpdatePagination()
        {
            lblPageInfo.Text = $"Страница: {currentPage} из {totalPages}";
            btnPrevPage.Enabled = currentPage > 1;
            btnNextPage.Enabled = currentPage < totalPages;
        }

        private void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadProducts();
            }
        }

        private void btnNextPage_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadProducts();
            }
        }

        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "PhotoColumn")
            {
                if (e.Value == DBNull.Value || e.Value == null || ((byte[])e.Value).Length == 0)
                {
                    e.Value = Properties.Resources.placeholder;
                    e.FormattingApplied = true;
                    return;
                }

                try
                {
                    byte[] imgBytes = (byte[])e.Value;
                    using (MemoryStream ms = new MemoryStream(imgBytes))
                    {
                        e.Value = new Bitmap(Image.FromStream(ms));
                    }
                    e.FormattingApplied = true;
                }
                catch
                {
                    e.Value = Properties.Resources.placeholder;
                    e.FormattingApplied = true;
                }
            }
        }

        private void ApplyConditionalFormatting()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["stock_quantity"].Value == null) continue;
                int stock = Convert.ToInt32(row.Cells["stock_quantity"].Value);

                if (stock == 0)
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
                else if (stock < 10)
                {
                    row.DefaultCellStyle.BackColor = Color.LightGoldenrodYellow;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e) { currentPage = 1; LoadProducts(); }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { currentPage = 1; LoadProducts(); }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { LoadProducts(); }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            comboBox2.SelectedIndex = 0;
            comboBox1.SelectedIndex = 0;
            currentPage = 1;
            LoadProducts();
        }

        private void button1_Click(object sender, EventArgs e) { this.Close(); }

        private void button13_Click(object sender, EventArgs e)
        {
            using (AddOrderForm addForm = new AddOrderForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK) LoadProducts();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар для изменения!");
                return;
            }
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);
            using (FormProductsEdit editForm = new FormProductsEdit(id))
            {
                if (editForm.ShowDialog() == DialogResult.OK) LoadProducts();
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                // ДЕЛАЕМ УНИКАЛЬНОЕ ИМЯ С ДАТОЙ И ВРЕМЕНЕМ
                FileName = "Товары_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // ПОЛУЧАЕМ ВСЕ ДАННЫЕ (запрашиваем 10000 строк вместо 10)
                    string search = textBox2.Text.Trim();
                    string status = comboBox2.SelectedItem?.ToString() ?? "Все";
                    string sort = comboBox1.SelectedItem?.ToString() ?? "Без сортировки";
                    DataTable fullData = DbManager.GetProducts(1, 10000, search, status, sort);

                    StringBuilder sb = new StringBuilder();

                    // Заголовки
                    for (int i = 0; i < fullData.Columns.Count; i++)
                        sb.Append(fullData.Columns[i].ColumnName + (i < fullData.Columns.Count - 1 ? ";" : ""));
                    sb.AppendLine();

                    // Данные
                    foreach (DataRow row in fullData.Rows)
                    {
                        for (int i = 0; i < fullData.Columns.Count; i++)
                        {
                            // Пропускаем колонку с картинками при экспорте, чтобы не ломать CSV
                            if (fullData.Columns[i].ColumnName == "image_path")
                                sb.Append("Изображение" + (i < fullData.Columns.Count - 1 ? ";" : ""));
                            else
                                sb.Append(row[i].ToString().Replace(";", ",") + (i < fullData.Columns.Count - 1 ? ";" : ""));
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show($"Экспортировано записей: {fullData.Rows.Count}", "Успех");
                }
                catch (Exception ex) { MessageBox.Show("Ошибка экспорта: " + ex.Message); }
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "CSV files (*.csv)|*.csv" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                    int importedCount = 0;

                    for (int i = 1; i < lines.Length; i++)
                    {
                        string[] parts = lines[i].Split(';');
                        if (parts.Length >= 3)
                        {
                            string name = parts[0];
                            string article = parts[1];
                            decimal price = Convert.ToDecimal(parts[2]);
                            int stock = parts.Length > 3 ? Convert.ToInt32(parts[3]) : 0;

                            DbManager.AddProduct(name, "", article, "", 0, 0, price, stock, 1, 1, 1, 1, 1, null);

                            importedCount++;
                        }
                    }
                    MessageBox.Show($"Импортировано записей: {importedCount}");
                    LoadProducts();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка импорта: " + ex.Message); }
            }
        }

        private void ExportToCsv(DataGridView dgv, string filePath)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                if (!dgv.Columns[i].Visible) continue;
                sb.Append(dgv.Columns[i].HeaderText);
                if (i < dgv.Columns.Count - 1) sb.Append(";");
            }
            sb.AppendLine();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    if (!dgv.Columns[i].Visible) continue;
                    object value = row.Cells[i].Value;
                    string text = value == null ? "" : value.ToString().Replace(";", ",");
                    sb.Append(text);
                    if (i < dgv.Columns.Count - 1) sb.Append(";");
                }
                sb.AppendLine();
            }
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }
    }
}