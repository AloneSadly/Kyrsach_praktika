using KyrsachGR.Scripts;
using System;
using System.Data;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;

namespace KyrsachGR.Forms
{
    public partial class WriteOffForm : Form
    {
        private string currentLogin;
        private int currentUserId;
        private DataTable writeOffTable;

        public WriteOffForm(string login)
        {
            InitializeComponent();
            this.currentLogin = login;
        }

        private void WriteOffForm_Load(object sender, EventArgs e)
        {
            lblUser.Text = $"Пользователь: {currentLogin}";

            // Получаем ID пользователя
            currentUserId = DbManager.GetUserIdByLogin(currentLogin);

            // Заполняем список товаров
            DataTable products = DbManager.GetProducts(1, 1000);
            cmbProduct.DataSource = products;
            cmbProduct.DisplayMember = "name";
            cmbProduct.ValueMember = "id";

            cmbReason.SelectedIndex = 0;

            // Инициализируем таблицу для акта
            writeOffTable = new DataTable();
            writeOffTable.Columns.Add("id", typeof(int));
            writeOffTable.Columns.Add("Товар", typeof(string));
            writeOffTable.Columns.Add("Кол-во", typeof(int));
            writeOffTable.Columns.Add("Цена", typeof(decimal));
            writeOffTable.Columns.Add("Сумма", typeof(decimal));
            writeOffTable.Columns.Add("Причина", typeof(string));

            dgvWriteOffs.DataSource = writeOffTable;
        }

        private void btnAddToList_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue == null) return;

            int prodId = Convert.ToInt32(cmbProduct.SelectedValue);
            string prodName = cmbProduct.Text;
            int qty = (int)numQty.Value;
            string reason = cmbReason.SelectedItem.ToString();

            // Получаем цену товара (используем GetProductById)
            DataTable prodData = DbManager.GetProductById(prodId);
            decimal price = Convert.ToDecimal(prodData.Rows[0]["price"]);
            int stock = Convert.ToInt32(prodData.Rows[0]["stock_quantity"]);

            if (qty > stock)
            {
                MessageBox.Show($"На складе только {stock} шт.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            writeOffTable.Rows.Add(prodId, prodName, qty, price, qty * price, reason);
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in writeOffTable.Rows)
                total += Convert.ToDecimal(row["Сумма"]);

            lblTotal.Text = $"Итого к списанию: {total:F2} руб.";
        }

        private void btnGenerateAct_Click(object sender, EventArgs e)
        {
            if (writeOffTable.Rows.Count == 0)
            {
                MessageBox.Show("Добавьте товары в акт!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Сохраняем каждую позицию в БД и обновляем остатки
                foreach (DataRow row in writeOffTable.Rows)
                {
                    int prodId = Convert.ToInt32(row["id"]);
                    int qty = Convert.ToInt32(row["Кол-во"]);
                    decimal sum = Convert.ToDecimal(row["Сумма"]);
                    string reason = row["Причина"].ToString();

                    DbManager.AddWriteOff(currentUserId, prodId, qty, sum, reason);
                }

                // 2. Генерируем Word-акт
                GenerateWordAct();

                MessageBox.Show("Списание выполнено, акт сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка списания: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateWordAct()
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Word Document (*.docx)|*.docx",
                FileName = $"Акт_списания_{DateTime.Now:yyyyMMdd}.docx"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            Word.Application app = new Word.Application();
            Word.Document doc = app.Documents.Add();
            app.Visible = false;

            // Заголовок
            Word.Paragraph title = doc.Paragraphs.Add();
            title.Range.Text = "АКТ О СПИСАНИИ ТОВАРОВ";
            title.Range.Font.Size = 16;
            title.Range.Font.Bold = 1;
            title.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
            title.Range.InsertParagraphAfter();

            // Инфо
            Word.Paragraph info = doc.Paragraphs.Add();
            info.Range.Text = $"Дата: {DateTime.Now:dd.MM.yyyy}\nОтветственный: {currentLogin}\n";
            info.Range.Font.Size = 12;
            info.Range.InsertParagraphAfter();

            // Таблица
            Word.Table table = doc.Tables.Add(info.Range, writeOffTable.Rows.Count + 1, 5);
            table.Borders.Enable = 1;
            string[] headers = { "Товар", "Кол-во", "Цена", "Сумма", "Причина" };
            for (int i = 0; i < headers.Length; i++)
                table.Cell(1, i + 1).Range.Text = headers[i];
            table.Rows[1].Range.Font.Bold = 1;

            for (int i = 0; i < writeOffTable.Rows.Count; i++)
            {
                table.Cell(i + 2, 1).Range.Text = writeOffTable.Rows[i]["Товар"].ToString();
                table.Cell(i + 2, 2).Range.Text = writeOffTable.Rows[i]["Кол-во"].ToString();
                table.Cell(i + 2, 3).Range.Text = writeOffTable.Rows[i]["Цена"].ToString();
                table.Cell(i + 2, 4).Range.Text = writeOffTable.Rows[i]["Сумма"].ToString();
                table.Cell(i + 2, 5).Range.Text = writeOffTable.Rows[i]["Причина"].ToString();
            }

            // Итог
            decimal total = 0;
            foreach (DataRow row in writeOffTable.Rows)
                total += Convert.ToDecimal(row["Сумма"]);

            Word.Paragraph footer = doc.Paragraphs.Add();
            footer.Range.Text = $"\nОБЩАЯ СУММА СПИСАНИЯ: {total:F2} руб.";
            footer.Range.Font.Size = 14;
            footer.Range.Font.Bold = 1;
            footer.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphRight;

            doc.SaveAs(sfd.FileName);
            doc.Close();
            app.Quit();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}