using KyrsachGR.Forms;
using KyrsachGR.Scripts;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using Word = Microsoft.Office.Interop.Word;

namespace KyrsachGR
{
    public partial class AllOrdersForm : Form
    {
        private int currentPage = 1;
        private int pageSize = 20;
        private int totalPages = 0;

        public AllOrdersForm()
        {
            InitializeComponent();

            dateTimePicker1.Value = DateTime.Now.AddYears(-2);

            TextChange.NumberChangeText(textBox2);
        }

        private void AllOrdersForm_Load(object sender, EventArgs e)
        {
            // НОВЫЕ СТАТУСЫ
            comboBox2.Items.AddRange(new string[] { "Все", "в сборке", "ожидает получения", "завершен", "отменен" });
            comboBox2.SelectedIndex = 0;

            comboBox1.Items.AddRange(new string[] { "По дате", "По сумме", "По клиенту" });
            comboBox1.SelectedIndex = 0;

            LoadOrders();
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;

        }

        private void LoadOrders()
        {
            try
            {
                string search = textBox2.Text.Trim();
                string status = comboBox2.SelectedItem?.ToString() ?? "Все";
                string sort = comboBox1.SelectedItem?.ToString() ?? "По дате";
                DateTime? filterDate = dateTimePicker1.Checked ? dateTimePicker1.Value.Date : (DateTime?)null;

                int totalRecords = DbManager.GetOrdersCount(search, status, filterDate);
                totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                if (totalPages < 1) totalPages = 1;
                if (currentPage > totalPages) currentPage = totalPages;

                DataTable dt = DbManager.GetOrders(currentPage, pageSize, search, status, sort, filterDate);
                dataGridView1.DataSource = dt;

                ApplyConditionalFormatting();
                lblPageInfo.Text = $"Страница: {currentPage} из {totalPages}";
                btnPrevPage.Enabled = currentPage > 1;
                btnNextPage.Enabled = currentPage < totalPages;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        // --- ФИЛЬТРЫ ---
        private void textBox2_TextChanged(object sender, EventArgs e) { currentPage = 1; LoadOrders(); }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { currentPage = 1; LoadOrders(); }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { currentPage = 1; LoadOrders(); }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { currentPage = 1; LoadOrders(); }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox2.Text = "";
            comboBox2.SelectedIndex = 0;
            comboBox1.SelectedIndex = 0;
            dateTimePicker1.Value = DateTime.Now.AddYears(-2);
            currentPage = 1;
            LoadOrders();
        }
        private void ApplyConditionalFormatting()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Статус"].Value == null) continue;
                string status = row.Cells["Статус"].Value.ToString().ToLower();

                switch (status)
                {
                    case "завершен":
                        row.DefaultCellStyle.BackColor = Color.LightGreen;
                        row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                        break;
                    case "отменен":
                        row.DefaultCellStyle.BackColor = Color.MistyRose;
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                        break;
                    case "ожидает получения":
                        row.DefaultCellStyle.BackColor = Color.LightGoldenrodYellow;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                        break;
                    case "в сборке":
                        row.DefaultCellStyle.BackColor = Color.White;
                        row.DefaultCellStyle.ForeColor = Color.Black;
                        break;
                }
            }
        }

        private void btnPrevPage_Click(object sender, EventArgs e) { if (currentPage > 1) { currentPage--; LoadOrders(); } }
        private void btnNextPage_Click(object sender, EventArgs e) { if (currentPage < totalPages) { currentPage++; LoadOrders(); } }
        private void button1_Click(object sender, EventArgs e) { this.Close(); }

        // ============================================================
        // ФОРМИРОВАНИЕ ЧЕКА В WORD
        // ============================================================
        private void button14_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заказ из таблицы!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var row = dataGridView1.SelectedRows[0];
                int receiptId = Convert.ToInt32(row.Cells["№ Чека"].Value);
                string date = Convert.ToDateTime(row.Cells["Дата"].Value).ToString("dd.MM.yyyy HH:mm");
                string seller = row.Cells["Продавец"].Value?.ToString();
                string customer = row.Cells["Клиент"].Value?.ToString();
                decimal total = Convert.ToDecimal(row.Cells["Сумма"].Value);

                DataTable items = DbManager.GetOrderItems(receiptId);

                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Word Document (*.docx)|*.docx",
                    FileName = $"Чек_№{receiptId}_{DateTime.Now:yyyyMMdd}.docx"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    Word.Application app = new Word.Application();
                    Word.Document doc = app.Documents.Add();
                    app.Visible = false;

                    // Заголовок
                    Word.Paragraph title = doc.Paragraphs.Add();
                    title.Range.Text = "МАГАЗИН ОБОЕВ";
                    title.Range.Font.Size = 20;
                    title.Range.Font.Bold = 1;
                    title.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                    title.Range.InsertParagraphAfter();

                    // Инфо
                    Word.Paragraph info = doc.Paragraphs.Add();
                    info.Range.Text = $"Чек №{receiptId}\nДата: {date}\nПродавец: {seller}\nКлиент: {customer}\n";
                    info.Range.Font.Size = 12;
                    info.Range.Font.Bold = 0;
                    info.Range.InsertParagraphAfter();

                    // Таблица
                    Word.Table table = doc.Tables.Add(info.Range, items.Rows.Count + 1, 4);
                    table.Borders.Enable = 1;
                    table.Cell(1, 1).Range.Text = "Товар";
                    table.Cell(1, 2).Range.Text = "Кол-во";
                    table.Cell(1, 3).Range.Text = "Цена";
                    table.Cell(1, 4).Range.Text = "Сумма";
                    table.Rows[1].Range.Font.Bold = 1;

                    for (int i = 0; i < items.Rows.Count; i++)
                    {
                        table.Cell(i + 2, 1).Range.Text = items.Rows[i]["Товар"].ToString();
                        table.Cell(i + 2, 2).Range.Text = items.Rows[i]["Кол-во"].ToString();
                        table.Cell(i + 2, 3).Range.Text = items.Rows[i]["Цена"].ToString();
                        table.Cell(i + 2, 4).Range.Text = items.Rows[i]["Сумма"].ToString();
                    }

                    // Итог
                    Word.Paragraph footer = doc.Paragraphs.Add();
                    footer.Range.Text = $"\nИТОГО К ОПЛАТЕ: {total} руб.\nСпасибо за покупку!";
                    footer.Range.Font.Size = 14;
                    footer.Range.Font.Bold = 1;
                    footer.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphRight;

                    doc.SaveAs(sfd.FileName);
                    doc.Close();
                    app.Quit();

                    MessageBox.Show("Чек в Word успешно сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        // ============================================================
        // УМНЫЙ ОТЧЕТ ЗА ПЕРИОД В EXCEL
        // ============================================================
        private void button15_Click(object sender, EventArgs e)
        {
            DateTime startDate = dateTimePicker2.Value.Date;
            DateTime endDate = dateTimePicker3.Value.Date.AddDays(1).AddSeconds(-1);

            if (startDate > endDate)
            {
                MessageBox.Show("Дата 'С' не может быть больше даты 'По'!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Получаем данные
                DataTable reportData = DbManager.GetOrdersForReport(startDate, endDate);
                int totalItems = DbManager.GetTotalItemsSold(startDate, endDate);

                if (reportData.Rows.Count == 0)
                {
                    MessageBox.Show("За выбранный период заказов нет.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                decimal totalSum = reportData.AsEnumerable().Sum(r => r.Field<decimal>("Сумма"));
                var top10 = reportData.AsEnumerable().OrderByDescending(r => r.Field<decimal>("Сумма")).Take(10).CopyToDataTable();

                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                    FileName = $"Отчет_{startDate:dd.MM.yyyy}_{dateTimePicker3.Value:dd.MM.yyyy}.xlsx"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // Создаем приложение Excel
                    Excel.Application excelApp = new Excel.Application();
                    excelApp.Visible = false;
                    excelApp.DisplayAlerts = false;

                    // Создаем книгу и лист
                    Excel.Workbook workbook = excelApp.Workbooks.Add();
                    Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];
                    worksheet.Name = "Отчет о продажах";

                    // --- 1. ЗАГОЛОВОК ---
                    Excel.Range titleRange = worksheet.Range["A1", "E1"];
                    titleRange.Merge();
                    titleRange.Value = "ОТЧЕТ О ПРОДАЖАХ";
                    titleRange.Font.Size = 16;
                    titleRange.Font.Bold = true;
                    titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                    // --- 2. СВОДКА ---
                    worksheet.Cells[3, 1] = "Период:";
                    worksheet.Cells[3, 2] = $"с {startDate:dd.MM.yyyy} по {dateTimePicker3.Value:dd.MM.yyyy}";

                    worksheet.Cells[4, 1] = "Всего заказов:";
                    worksheet.Cells[4, 2] = reportData.Rows.Count;

                    worksheet.Cells[5, 1] = "Продано единиц товара:";
                    worksheet.Cells[5, 2] = $"{totalItems} шт.";

                    worksheet.Cells[6, 1] = "Общая выручка:";
                    worksheet.Cells[6, 2] = $"{totalSum:N2} руб.";

                    // Жирный шрифт для левой колонки сводки
                    worksheet.Range["A3", "A6"].Font.Bold = true;

                    // --- 3. ТАБЛИЦА ТОП-10 ---
                    int startRow = 8;
                    worksheet.Cells[startRow, 1] = "ТОП-10 САМЫХ ДОРОГИХ ЗАКАЗОВ:";
                    worksheet.Range[$"A{startRow}", $"E{startRow}"].Font.Bold = true;
                    worksheet.Range[$"A{startRow}", $"E{startRow}"].Font.Size = 12;

                    // Заголовки таблицы
                    int headerRow = startRow + 1;
                    worksheet.Cells[headerRow, 1] = "№ Чека";
                    worksheet.Cells[headerRow, 2] = "Дата";
                    worksheet.Cells[headerRow, 3] = "Продавец";
                    worksheet.Cells[headerRow, 4] = "Клиент";
                    worksheet.Cells[headerRow, 5] = "Сумма";

                    // Стилизация заголовков таблицы
                    Excel.Range headerRange = worksheet.Range[$"A{headerRow}", $"E{headerRow}"];
                    headerRange.Font.Bold = true;
                    headerRange.Interior.Color = Excel.XlRgbColor.rgbLightGray;
                    headerRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;

                    // Заполнение данных
                    for (int i = 0; i < top10.Rows.Count; i++)
                    {
                        int currentRow = headerRow + 1 + i;
                        worksheet.Cells[currentRow, 1] = top10.Rows[i]["№ Чека"].ToString();
                        worksheet.Cells[currentRow, 2] = Convert.ToDateTime(top10.Rows[i]["Дата"]).ToString("dd.MM.yyyy");
                        worksheet.Cells[currentRow, 3] = top10.Rows[i]["Продавец"].ToString();
                        worksheet.Cells[currentRow, 4] = top10.Rows[i]["Клиент"].ToString();
                        worksheet.Cells[currentRow, 5] = top10.Rows[i]["Сумма"].ToString();
                    }

                    // Рамки для всей таблицы
                    int endTableRow = headerRow + top10.Rows.Count;
                    Excel.Range tableRange = worksheet.Range[$"A{headerRow}", $"E{endTableRow}"];
                    tableRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    tableRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;

                    // Выравнивание колонки с суммой по правому краю
                    worksheet.Range[$"E{headerRow}", $"E{endTableRow}"].HorizontalAlignment = Excel.XlHAlign.xlHAlignRight;

                    // --- 4. АВТОШИРИНА КОЛОНОК ---
                    worksheet.Columns.AutoFit();

                    // --- 5. СОХРАНЕНИЕ И ЗАКРЫТИЕ ---
                    workbook.SaveAs(sfd.FileName);
                    workbook.Close();
                    excelApp.Quit();

                    // Очистка памяти (чтобы Excel не висел в диспетчере задач)
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

                    MessageBox.Show("Отчет в Excel успешно сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании отчета: " + ex.Message);
            }
        }
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Проверяем, что кликнули именно по строке с данными (а не по шапке)
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Берем выбранную строку
                    var row = dataGridView1.Rows[e.RowIndex];

                    // Извлекаем данные из ячеек (названия колонок должны точно совпадать с теми, что в SQL-запросе)
                    int receiptId = Convert.ToInt32(row.Cells["№ Чека"].Value);
                    string date = Convert.ToDateTime(row.Cells["Дата"].Value).ToString("dd.MM.yyyy HH:mm");
                    string seller = row.Cells["Продавец"].Value?.ToString() ?? "Не указан";
                    string customer = row.Cells["Клиент"].Value?.ToString() ?? "Не указан";
                    decimal total = Convert.ToDecimal(row.Cells["Сумма"].Value);
                    string status = row.Cells["Статус"].Value?.ToString() ?? "Не указан";

                    // Создаем и открываем форму состава заказа, передавая в нее данные
                    using (var detailsForm = new OrderDetailsForm(receiptId, date, seller, customer, total, status))
                    {
                        detailsForm.ShowDialog();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при открытии деталей заказа: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}