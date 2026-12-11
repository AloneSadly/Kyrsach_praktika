using KyrsachGR.Forms;
using KyrsachGR.Scripts;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace KyrsachGR
{
    public partial class Order_create : Form
    {
        private readonly BindingList<CartItem> cart = new BindingList<CartItem>();
        private string currentUserLogin;

        public int SellerId { get; set; } = 3;

        // Пустой конструктор оставляем на всякий случай
        public Order_create()
        {
            InitializeComponent();
            TextChange.TextChangeEdit(txtSearch);
        }

        // НОВЫЙ КОНСТРУКТОР ДЛЯ ПРОДАВЦА
        public Order_create(string login) : this()
        {
            this.currentUserLogin = login;
        }

        private void Order_create_Load(object sender, EventArgs e)
        {
            LoadUserGreeting();
            LoadCategoriesAndSort();
            LoadProducts();
        }

        private void LoadUserGreeting()
        {
            if (!string.IsNullOrEmpty(currentUserLogin))
            {
                DataTable dt = DbManager.GetUserInfo(currentUserLogin);
                if (dt.Rows.Count > 0)
                {
                    string fullName = dt.Rows[0]["full_name"].ToString();
                    lblWelcome.Text = $"Добро пожаловать, {FormatHelper.ShortenName(fullName)}!";
                }
                else
                {
                    lblWelcome.Text = "Пользователь не найден в БД";
                }
            }
            else
            {
                lblWelcome.Visible = false;
            }
        }

        private void LoadCategoriesAndSort()
        {
            try
            {
                DataTable categories = DbManager.GetCategories();
                DataRow allRow = categories.NewRow();
                allRow["categ_id"] = 0;
                allRow["name"] = "Все категории";
                categories.Rows.InsertAt(allRow, 0);

                cmbCategory.DataSource = categories;
                cmbCategory.DisplayMember = "name";
                cmbCategory.ValueMember = "categ_id";
                cmbCategory.SelectedIndex = 0;
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки категорий: " + ex.Message); }

            cmbSort.Items.Clear();
            cmbSort.Items.AddRange(new string[] { "Без сортировки", "По цене (возр.)", "По цене (убыв.)" });
            cmbSort.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                string sort = cmbSort.SelectedItem?.ToString() ?? "Без сортировки";
                int catId = (cmbCategory.SelectedValue is int v) ? v : 0;

                DataTable dt = DbManager.GetProducts(1, 1000, search, "Все", sort, catId);

                DisposeProductCards();

                flowProducts.SuspendLayout();
                foreach (DataRow row in dt.Rows)
                    flowProducts.Controls.Add(CreateProductCard(row));
                flowProducts.ResumeLayout();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        // ... (Методы DisposeProductCards, CreateProductCard, LoadProductImage, AddToCart, UpdateCartButton остаются БЕЗ ИЗМЕНЕНИЙ, как у тебя были) ...

        private void DisposeProductCards()
        {
            foreach (Control card in flowProducts.Controls.Cast<Control>().ToArray())
            {
                foreach (Control child in card.Controls)
                {
                    if (child is PictureBox pb && pb.Image != null)
                    {
                        var img = pb.Image;
                        pb.Image = null;
                        img.Dispose();
                    }
                }
                card.Dispose();
            }
            flowProducts.Controls.Clear();
        }

        private Panel CreateProductCard(DataRow row)
        {
            byte[] imgBytes = null;
            if (row["image_path"] != DBNull.Value)
                imgBytes = (byte[])row["image_path"];

            var item = new CartItem
            {
                ProductId = Convert.ToInt32(row["id"]),
                Name = row["name"].ToString(),
                Price = Convert.ToDecimal(row["price"]),
                ImageData = imgBytes,
                MaxStock = Convert.ToInt32(row["stock_quantity"])
            };

            // Увеличиваем карточку, чтобы влезло больше текста
            Panel card = new Panel
            {
                Width = 220,
                Height = 340,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                Cursor = Cursors.Hand,
                Tag = item
            };

            // 1. Картинка
            var pb = new PictureBox
            {
                Width = 200,
                Height = 160,
                Location = new Point(9, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 245, 245),
                Image = LoadProductImage(item.ImageData)
            };

            // 2. Название (жирное)
            var lblName = new Label
            {
                Text = item.Name,
                Location = new Point(9, 175),
                Width = 200,
                Height = 40,
                Font = new Font("Verdana", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50)
            };

            // 3. Артикул и Категория (серые, мелкие)
            var lblInfo = new Label
            {
                Text = $"Арт: {row["article"]} | {row["category"]}",
                Location = new Point(9, 215),
                Width = 200,
                Font = new Font("Verdana", 8),
                ForeColor = Color.Gray
            };

            // 4. Размер, материал и страна (серые, мелкие)
            var lblDetails = new Label
            {
                Text = $"{row["width"]}x{row["length"]} м | {row["material"]}\n{row["country"]} | {row["color"]}",
                Location = new Point(9, 235),
                Width = 200,
                Height = 35,
                Font = new Font("Verdana", 8),
                ForeColor = Color.DimGray
            };

            // 5. Цена (зеленая, крупная)
            var lblPrice = new Label
            {
                Text = $"{item.Price:F2} руб.",
                Location = new Point(9, 275),
                Width = 200,
                Font = new Font("Verdana", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(76, 175, 80)
            };

            // 6. Остаток
            var lblStock = new Label
            {
                Name = "lblStock",
                Text = $"Остаток: {row["stock_quantity"]}",
                Location = new Point(9, 310),
                Width = 200,
                Font = new Font("Verdana", 8),
                ForeColor = Color.Gray
            };

            card.Controls.AddRange(new Control[] { pb, lblName, lblInfo, lblDetails, lblPrice, lblStock });

            // 7. ВСПЛЫВАЮЩАЯ ПОДСКАЗКА (ToolTip) с описанием и производителем
            ToolTip toolTip = new ToolTip();
            toolTip.AutoPopDelay = 10000; // Держится 10 секунд
            toolTip.InitialDelay = 500;
            toolTip.ReshowDelay = 100;

            string tooltipText = $"Производитель: {row["manufacturer"]}\n" +
                                 $"Рисунок: {row["pattern"]}\n\n" +
                                 $"{row["description"]}";

            // Привязываем подсказку ко всем элементам карточки
            toolTip.SetToolTip(card, tooltipText);
            toolTip.SetToolTip(pb, tooltipText);
            toolTip.SetToolTip(lblName, tooltipText);
            toolTip.SetToolTip(lblDetails, tooltipText);

            // Эффект наведения
            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(240, 248, 255);
            card.MouseLeave += (s, e) => card.BackColor = Color.White;

            // События клика (двойной клик)
            EventHandler onDoubleClick = (s, e) => AddToCart(item);
            card.DoubleClick += onDoubleClick;
            pb.DoubleClick += onDoubleClick;
            lblName.DoubleClick += onDoubleClick;
            lblPrice.DoubleClick += onDoubleClick;

            card.ContextMenuStrip = contextMenuProduct;
            contextMenuProduct.Items[0].Tag = item;

            return card;
        }

        private Image LoadProductImage(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0)
                return new Bitmap(Properties.Resources.placeholder);

            try
            {
                using (MemoryStream ms = new MemoryStream(imageData))
                using (Image img = Image.FromStream(ms))
                    return new Bitmap(img);
            }
            catch { return new Bitmap(Properties.Resources.placeholder); }
        }

        private void AddToCart(CartItem product)
        {
            var existing = cart.FirstOrDefault(x => x.ProductId == product.ProductId);

            if (existing != null)
            {
                if (existing.Quantity >= existing.MaxStock)
                {
                    MessageBox.Show($"Товара \"{product.Name}\" больше нет на складе (макс. {existing.MaxStock} шт.)!",
                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                existing.Quantity++;
            }
            else
            {
                if (product.MaxStock <= 0)
                {
                    MessageBox.Show($"Товар \"{product.Name}\" отсутствует на складе!",
                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    Name = product.Name,
                    Price = product.Price,
                    ImageData = product.ImageData,
                    MaxStock = product.MaxStock,
                    Quantity = 1
                });
            }
            UpdateCartButton();
        }

        private void UpdateCartButton()
        {
            int total = cart.Sum(x => x.Quantity);
            btnCart.Text = $"Корзина ({total})";
            UpdateProductCardsAvailability();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadProducts();
        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e) => LoadProducts();
        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => LoadProducts();

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            if (cmbSort.Items.Count > 0) cmbSort.SelectedIndex = 0;
            LoadProducts();
        }

        private void menuItemAddToCart_Click(object sender, EventArgs e)
        {
            if (((ToolStripItem)sender).Tag is CartItem item)
                AddToCart(item);
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста. Добавьте товары!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var cartForm = new CartForm(cart, SellerId))
            {
                var result = cartForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    cart.Clear();
                }

                UpdateCartButton();
                LoadProducts();
            }
        }

        private void UpdateProductCardsAvailability()
        {
            foreach (Control c in flowProducts.Controls)
            {
                if (c is Panel card && card.Tag is CartItem item)
                {
                    var lblStock = card.Controls.OfType<Label>().FirstOrDefault(l => l.Name == "lblStock");
                    if (lblStock != null)
                    {
                        var cartItem = cart.FirstOrDefault(x => x.ProductId == item.ProductId);
                        int inCart = cartItem != null ? cartItem.Quantity : 0;
                        int available = item.MaxStock - inCart;

                        if (available > 0)
                        {
                            lblStock.Text = $"Остаток: {available}";
                            lblStock.ForeColor = Color.Gray;
                        }
                        else
                        {
                            lblStock.Text = "Нет в наличии";
                            lblStock.ForeColor = Color.Red;
                        }
                    }
                }
            }
        }

        private void panelTop_Paint(object sender, PaintEventArgs e) { }

        // КНОПКА ВЫХОДА (стрелочка "Назад")
        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти из учетной записи?", "Выход",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Restart(); // Перезапускает программу и возвращает на форму Авторизации
                Environment.Exit(0);
            }
        }
    }
}