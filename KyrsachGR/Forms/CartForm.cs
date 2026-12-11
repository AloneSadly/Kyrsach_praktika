using KyrsachGR.Scripts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;


namespace KyrsachGR.Forms
{
    public partial class CartForm : Form
    {
        private readonly BindingList<CartItem> _cart;
        private readonly int _sellerId;

        public CartForm(BindingList<CartItem> cart, int sellerId)
        {
            InitializeComponent();
           

            _cart = cart;
            _sellerId = sellerId;

            TextChange.TextChangeName(txtCustomerName);

            deleteToolStripMenuItem.Click -= deleteToolStripMenuItem_Click;
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;

            SetupGrid();

            // Покраска кнопок + и -
            dgvCart.Columns["btnPlus"].DefaultCellStyle.BackColor = Color.LightGreen;
            dgvCart.Columns["btnPlus"].DefaultCellStyle.Font = new Font(dgvCart.Font, FontStyle.Bold);
            dgvCart.Columns["btnMinus"].DefaultCellStyle.BackColor = Color.LightCoral;
            dgvCart.Columns["btnMinus"].DefaultCellStyle.Font = new Font(dgvCart.Font, FontStyle.Bold);

            RefreshTotals();
        }

        // ============================================================
        // ВСТАВЬ МЕТОД OnLoad СЮДА (отдельным блоком, после конструктора)
        // ============================================================
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Если корзина пуста при открытии — сразу закрываем форму
            if (_cart == null || _cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста! Форма будет закрыта.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void SetupGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Name", HeaderText = "Товар", ReadOnly = true, FillWeight = 35 });

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Price",
                HeaderText = "Цена",
                ReadOnly = true,
                FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" }
            });

            // --- КНОПКА МИНУС ---
            dgvCart.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "btnMinus",
                HeaderText = "",
                Text = "-",
                UseColumnTextForButtonValue = true,
                Width = 35,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                FlatStyle = FlatStyle.Flat
            });

            // --- КОЛОНКА КОЛИЧЕСТВО ---
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Кол-во",
                ReadOnly = true, // Теперь менять можно только кнопками (чтобы не вводили буквы)
                Width = 60,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // --- КНОПКА ПЛЮС ---
            dgvCart.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "btnPlus",
                HeaderText = "",
                Text = "+",
                UseColumnTextForButtonValue = true,
                Width = 35,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                FlatStyle = FlatStyle.Flat
            });

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Total",
                HeaderText = "Сумма",
                ReadOnly = true,
                FillWeight = 25,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" }
            });

            dgvCart.DataSource = _cart;
            dgvCart.ContextMenuStrip = contextMenuCart;

            dgvCart.CellValueChanged += DgvCart_CellValueChanged;
            dgvCart.CurrentCellDirtyStateChanged += DgvCart_CurrentCellDirtyStateChanged;
            dgvCart.CellContentClick += DgvCart_CellContentClick; // <-- ДОБАВЛЯЕМ ОБРАБОТЧИК КЛИКА ПО КНОПКАМ
            dgvCart.DataError += (s, e) => { e.ThrowException = false; e.Cancel = true; };

            _cart.ListChanged += Cart_ListChanged;
        }
        private void DgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var item = _cart[e.RowIndex];
            string columnName = dgvCart.Columns[e.ColumnIndex].Name;

            // Если нажали на "МИНУС"
            if (columnName == "btnMinus")
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--; // Уменьшаем на 1
                    dgvCart.InvalidateRow(e.RowIndex); // Обновляем строку
                    RefreshTotals();
                }
                else
                {
                    // Если осталось 1, предлагаем удалить с подтверждением
                    var answer = MessageBox.Show(
                        $"Удалить товар \"{item.Name}\" из корзины?",
                        "Подтверждение",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (answer == DialogResult.Yes)
                    {
                        _cart.RemoveAt(e.RowIndex);
                        RefreshTotals();
                    }
                }
            }
            // Если нажали на "ПЛЮС"
            else if (columnName == "btnPlus")
            {
                if (item.Quantity >= item.MaxStock)
                {
                    MessageBox.Show($"На складе осталось только {item.MaxStock} шт. товара \"{item.Name}\".",
                        "Ограничение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                item.Quantity++; // Увеличиваем на 1
                dgvCart.InvalidateRow(e.RowIndex); // Обновляем строку
                RefreshTotals();
            }
        }
        private void DgvCart_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvCart.IsCurrentCellDirty)
                dgvCart.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
        private void DgvCart_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvCart.Columns[e.ColumnIndex].DataPropertyName != "Quantity") return;

            var item = _cart[e.RowIndex];

            if (item.Quantity > item.MaxStock)
            {
                MessageBox.Show($"На складе осталось только {item.MaxStock} шт. товара \"{item.Name}\".",
                    "Ограничение количества", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                item.Quantity = item.MaxStock;
                dgvCart.Invalidate(); 
                return;
            }

            if (item.Quantity > 0)
            {
                RefreshTotals();
                return;
            }

            var answer = MessageBox.Show(
                $"Удалить товар \"{item.Name}\" из корзины?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
                _cart.RemoveAt(e.RowIndex);
            else
                item.Quantity = 1;

            RefreshTotals();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0) return;

            var item = _cart[dgvCart.SelectedRows[0].Index];
            var answer = MessageBox.Show(
                $"Вы уверены, что хотите удалить \"{item.Name}\" из корзины?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                _cart.Remove(item);
                RefreshTotals();
            }
        }

        private void RefreshTotals()
        {
            decimal subtotal = _cart.Sum(x => x.Total);

            decimal discountPercent = 0;
            if (subtotal >= 70000) discountPercent = 15;
            else if (subtotal >= 50000) discountPercent = 10;
            else if (subtotal >= 30000) discountPercent = 5;

            decimal discountSum = subtotal * (discountPercent / 100);
            decimal total = subtotal - discountSum;

            lblSubtotalAmount.Text = $"{subtotal:F2} руб.";
            lblDiscountPercent.Text = $"{discountPercent} %";
            lblDiscountSum.Text = $"{discountSum:F2} руб.";
            lblTotalAmount.Text = $"{total:F2} руб.";
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Введите ФИО клиента!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerName.Focus();
                return;
            }
            if (!txtCustomerPhone.MaskFull)
            {
                MessageBox.Show("Введите корректный номер телефона!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerPhone.Focus();
                return;
            }

            try
            {
                decimal subtotal = _cart.Sum(x => x.Total);
                decimal discountPercent = 0;
                if (subtotal >= 70000) discountPercent = 15;
                else if (subtotal >= 50000) discountPercent = 10;
                else if (subtotal >= 30000) discountPercent = 5;
                decimal total = subtotal - subtotal * (discountPercent / 100);

                DataTable items = new DataTable();
                items.Columns.Add("id", typeof(int));
                items.Columns.Add("quantity", typeof(int));
                items.Columns.Add("price", typeof(decimal));

                foreach (var item in _cart)
                    items.Rows.Add(item.ProductId, item.Quantity, item.Price);

                // Создаем заказ в БД
                int receiptId = DbManager.CreateReceipt(
                    DateTime.Now,
                    total,
                    _sellerId,
                    txtCustomerName.Text.Trim(),
                    txtCustomerPhone.Text,
                    items);

                // Спрашиваем, нужно ли распечатать чек
                var result = MessageBox.Show($"Заказ успешно оформлен!\nНомер чека: {receiptId}\n\nЖелаете распечатать чек в Word?",
                    "Успех", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    GenerateWordReceipt(receiptId, total);
                }

                this.DialogResult = DialogResult.OK;
                this.Close(); // Закрываем только корзину, каталог останется открытым
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании заказа:\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //МЕТОД ДЛЯ ГЕНЕРАЦИИ WORD-ЧЕКА
        private void GenerateWordReceipt(int receiptId, decimal total)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Word Document (*.docx)|*.docx",
                FileName = $"Чек_№{receiptId}_{DateTime.Now:yyyyMMdd}.docx"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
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
                    info.Range.Text = $"Чек №{receiptId}\nДата: {DateTime.Now:dd.MM.yyyy HH:mm}\nКлиент: {txtCustomerName.Text}\nТелефон: {txtCustomerPhone.Text}\n";
                    info.Range.Font.Size = 12;
                    info.Range.Font.Bold = 0;
                    info.Range.InsertParagraphAfter();

                    // Таблица
                    Word.Table table = doc.Tables.Add(info.Range, _cart.Count + 1, 4);
                    table.Borders.Enable = 1;
                    table.Cell(1, 1).Range.Text = "Товар";
                    table.Cell(1, 2).Range.Text = "Кол-во";
                    table.Cell(1, 3).Range.Text = "Цена";
                    table.Cell(1, 4).Range.Text = "Сумма";
                    table.Rows[1].Range.Font.Bold = 1;

                    for (int i = 0; i < _cart.Count; i++)
                    {
                        table.Cell(i + 2, 1).Range.Text = _cart[i].Name;
                        table.Cell(i + 2, 2).Range.Text = _cart[i].Quantity.ToString();
                        table.Cell(i + 2, 3).Range.Text = _cart[i].Price.ToString("F2");
                        table.Cell(i + 2, 4).Range.Text = _cart[i].Total.ToString("F2");
                    }

                    // Итог
                    Word.Paragraph footer = doc.Paragraphs.Add();
                    footer.Range.Text = $"\nИТОГО К ОПЛАТЕ: {total:F2} руб.\nСпасибо за покупку!";
                    footer.Range.Font.Size = 14;
                    footer.Range.Font.Bold = 1;
                    footer.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphRight;

                    doc.SaveAs(sfd.FileName);
                    doc.Close();
                    app.Quit();

                    // Очистка памяти COM-объектов
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(footer);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(table);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(info);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(title);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(doc);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(app);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при создании Word-чека: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void Cart_ListChanged(object sender, ListChangedEventArgs e)
        {
            // Если корзина опустела в процессе работы — закрываем форму
            if (_cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста! Форма будет закрыта.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.Cancel;
                this.Close();
                return;
            }

            RefreshTotals();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_cart != null) _cart.ListChanged -= Cart_ListChanged;
            base.OnFormClosed(e);
        }

    }
}
