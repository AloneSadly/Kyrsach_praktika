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

            // --- РАСЧЕТ СКИДКИ ПО ТЗ ---
            int stock = Convert.ToInt32(row["stock_quantity"]);
            int discountPercent = 0;
            if (stock > 1000) discountPercent = 20;
            else if (stock > 500) discountPercent = 15;
            else if (stock > 200) discountPercent = 10;

            decimal originalPrice = Convert.ToDecimal(row["price"]);
            decimal finalPrice = originalPrice - (originalPrice * discountPercent / 100);

            var item = new CartItem
            {
                ProductId = Convert.ToInt32(row["id"]),
                Name = row["name"].ToString(),
                Price = originalPrice, // В корзину кладем оригинальную цену (или можно класть финальную, зависит от логики)
                ImageData = imgBytes,
                MaxStock = stock
            };

            // --- СОЗДАНИЕ КАРТОЧКИ (3 КОЛОНКИ) ---
            Panel card = new Panel
            {
                Width = 350, // Шире, так как 3 колонки
                Height = 160,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                Cursor = Cursors.Hand,
                Tag = item
            };

            // 1 КОЛОНКА: Фото (Слева)
            var pb = new PictureBox
            {
                Width = 120,
                Height = 120,
                Location = new Point(10, 20),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            // Заглушка, если фото нет
            if (item.ImageData != null && item.ImageData.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(item.ImageData))
                using (Image img = Image.FromStream(ms))
                {
                    pb.Image = new Bitmap(img);
                }
            }
            else
            {
                pb.Image = Properties.Resources.placeholder; // Картинка из ресурсов
            }

            // 2 КОЛОНКА: Информация (Центр)
            var lblName = new Label
            {
                Text = item.Name,
                Location = new Point(140, 15),
                Width = 130,
                Height = 40,
                Font = new Font("Verdana", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50)
            };

            var lblInfo = new Label
            {
                Text = $"Арт: {row["article"]}\n{row["width"]}x{row["length"]} м\n{row["country"]}",
                Location = new Point(140, 55),
                Width = 130,
                Height = 50,
                Font = new Font("Verdana", 7.5f),
                ForeColor = Color.Gray
            };

            var lblStock = new Label
            {
                Name = "lblStock",
                Text = $"Остаток: {stock}",
                Location = new Point(140, 115),
                Width = 130,
                Font = new Font("Verdana", 8),
                ForeColor = Color.DimGray
            };

            // 3 КОЛОНКА: Скидка и Цена (Справа)
            var panelPrice = new Panel
            {
                Location = new Point(275, 15),
                Width = 65,
                Height = 120
            };

            if (discountPercent > 0)
            {
                // Если есть скидка, показываем старую цену (зачеркнутую) и новую
                var lblOldPrice = new Label
                {
                    Text = $"{originalPrice:F0}р",
                    Location = new Point(0, 30),
                    Width = 65,
                    Font = new Font("Verdana", 8, FontStyle.Strikeout),
                    ForeColor = Color.Gray,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                var lblDiscountBadge = new Label
                {
                    Text = $"-{discountPercent}%",
                    Location = new Point(0, 50),
                    Width = 65,
                    Height = 25,
                    Font = new Font("Verdana", 10, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(244, 67, 54), // Красный фон
                    TextAlign = ContentAlignment.MiddleCenter
                };

                var lblNewPrice = new Label
                {
                    Text = $"{finalPrice:F0}р",
                    Location = new Point(0, 80),
                    Width = 65,
                    Font = new Font("Verdana", 11, FontStyle.Bold),
                    ForeColor = Color.FromArgb(76, 175, 80), // Зеленый
                    TextAlign = ContentAlignment.MiddleCenter
                };

                panelPrice.Controls.Add(lblOldPrice);
                panelPrice.Controls.Add(lblDiscountBadge);
                panelPrice.Controls.Add(lblNewPrice);
            }
            else
            {
                // Если скидки нет, просто выводим цену! f

                var lblNewPrice = new Label
                {
                    Text = $"{originalPrice:F0}р",
                    Location = new Point(0, 50),
                    Width = 65,
                    Font = new Font("Verdana", 11, FontStyle.Bold),
                    ForeColor = Color.FromArgb(76, 175, 80),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                panelPrice.Controls.Add(lblNewPrice);
            }

            // Собираем карточку
            card.Controls.Add(pb);
            card.Controls.Add(lblName);
            card.Controls.Add(lblInfo);
            card.Controls.Add(lblStock);
            card.Controls.Add(panelPrice);

            // Всплывающая подсказка (описание)
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(card, row["description"].ToString());
            toolTip.SetToolTip(pb, row["description"].ToString());

            // Эффект наведения
            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(240, 248, 255);
            card.MouseLeave += (s, e) => card.BackColor = Color.White;

            // Событие двойного клика (добавление в корзину)
            EventHandler onDoubleClick = (s, e) => AddToCart(item);
            card.DoubleClick += onDoubleClick;
            pb.DoubleClick += onDoubleClick;
            lblName.DoubleClick += onDoubleClick;

            // Контекстное меню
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