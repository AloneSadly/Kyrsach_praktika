using KyrsachGR.Scripts;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace KyrsachGR
{
    public partial class FormProductsEdit : Form
    {
        private int productId;
        private byte[] selectedImageBytes = null;
        private const int MaxPhotoSizeMB = 5;


        public FormProductsEdit(int id)
        {
            InitializeComponent();
            this.productId = id;

            LoadComboBoxes();
            LoadProductData();


            TextChange.TextChangeEdit(txtName);
            TextChange.NumberChangeText(txtPrice);
            TextChange.NumberChange(txtStockQuantity);
            TextChange.NumberChangeText(txtWidth);
            TextChange.NumberChangeText(txtLength);
        }

        // Загрузка справочников в ComboBox
        private void LoadComboBoxes()
        {
            try
            {
                cmbCategory.DataSource = DbManager.GetCategories();
                cmbCategory.DisplayMember = "name";
                cmbCategory.ValueMember = "categ_id";

                txtCountry.DataSource = DbManager.GetCountries();
                txtCountry.DisplayMember = "name";
                txtCountry.ValueMember = "country_id";

                txtMaterial.DataSource = DbManager.GetMaterials();
                txtMaterial.DisplayMember = "name";
                txtMaterial.ValueMember = "material_id";

                txtColor.DataSource = DbManager.GetColors();
                txtColor.DisplayMember = "name";
                txtColor.ValueMember = "color_id";

                txtPattern.DataSource = DbManager.GetPatterns();
                txtPattern.DisplayMember = "name";
                txtPattern.ValueMember = "pattern_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки справочников: " + ex.Message);
            }
            try
            {
                cmbCategory.DataSource = DbManager.GetCategories();
                cmbCategory.DisplayMember = "name";
                cmbCategory.ValueMember = "categ_id";

                txtCountry.DataSource = DbManager.GetCountries();
                txtCountry.DisplayMember = "name";
                txtCountry.ValueMember = "country_id";

                txtMaterial.DataSource = DbManager.GetMaterials();
                txtMaterial.DisplayMember = "name";
                txtMaterial.ValueMember = "material_id";

                txtColor.DataSource = DbManager.GetColors();
                txtColor.DisplayMember = "name";
                txtColor.ValueMember = "color_id";

                txtPattern.DataSource = DbManager.GetPatterns();
                txtPattern.DisplayMember = "name";
                txtPattern.ValueMember = "pattern_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки справочников: " + ex.Message);
            }
        }

        // Загрузка данных конкретного товара
        private void LoadProductData()
        {
            try
            {
                DataTable dt = DbManager.GetProductById(productId);
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    txtName.Text = row["name"].ToString();
                    txtDescription.Text = row["description"].ToString();
                    txtArticle.Text = row["article"].ToString();
                    txtManufacturer.Text = row["manufacturer"].ToString();
                    txtWidth.Text = row["width"].ToString();
                    txtLength.Text = row["length"].ToString();
                    txtPrice.Text = row["price"].ToString();
                    txtStockQuantity.Text = row["stock_quantity"].ToString();

                    SetComboValue(cmbCategory, row["category_id"]);
                    SetComboValue(txtCountry, row["country_country_id"]);
                    SetComboValue(txtMaterial, row["material_material_id"]);
                    SetComboValue(txtColor, row["color_color_id"]);
                    SetComboValue(txtPattern, row["pattern_pattern_id"]);

                    // --- ЗАГРУЗКА ФОТО ИЗ БД ---
                    if (row["image_path"] != DBNull.Value)
                    {
                        selectedImageBytes = (byte[])row["image_path"];
                        using (MemoryStream ms = new MemoryStream(selectedImageBytes))
                        {
                            pbPhoto.Image =  Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        selectedImageBytes = null;
                        pbPhoto.Image = Properties.Resources.placeholder;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных товара: " + ex.Message);
            }
        }

        // Вспомогательный метод для безопасной установки значения в ComboBox
        private void SetComboValue(ComboBox cmb, object value)
        {
            if (value != DBNull.Value && value != null)
            {
                try
                {
                    cmb.SelectedValue = Convert.ToInt32(value);
                }
                catch
                {
                    // Если не удалось установить, оставляем первое значение по умолчанию
                }
                if (value != DBNull.Value && value != null)
                {
                    try { cmb.SelectedValue = Convert.ToInt32(value); } catch { }
                }
            }
        }

        // Кнопка СОХРАНИТЬ
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Заполните хотя бы Название и Цену!");
                return;
            }

            try
            {
                decimal price = Convert.ToDecimal(txtPrice.Text);
                int stock = string.IsNullOrEmpty(txtStockQuantity.Text) ? 0 : Convert.ToInt32(txtStockQuantity.Text);
                decimal w = string.IsNullOrEmpty(txtWidth.Text) ? 0 : Convert.ToDecimal(txtWidth.Text);
                decimal l = string.IsNullOrEmpty(txtLength.Text) ? 0 : Convert.ToDecimal(txtLength.Text);


                if (price < 300) { MessageBox.Show("Цена не может быть меньше 300 руб."); return; }
                if (w < 0.5m) { MessageBox.Show("Ширина не может быть меньше 0.5 м."); return; }
                if (l < 2.5m) { MessageBox.Show("Длина не может быть меньше 2.5 м."); return; }

                int catId = Convert.ToInt32(cmbCategory.SelectedValue);
                int countryId = Convert.ToInt32(txtCountry.SelectedValue);
                int materialId = Convert.ToInt32(txtMaterial.SelectedValue);
                int colorId = Convert.ToInt32(txtColor.SelectedValue);
                int patternId = Convert.ToInt32(txtPattern.SelectedValue);

                // Передаем байты фото (5-й элемент с конца)
                DbManager.UpdateProduct(
                    productId,
                    txtName.Text, txtDescription.Text, txtArticle.Text, txtManufacturer.Text,
                    w, l, price, stock, catId, materialId, colorId, countryId, patternId,
                    selectedImageBytes // <--- ПЕРЕДАЕМ ФОТО
                );

                MessageBox.Show("Товар успешно обновлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте правильность ввода чисел (цена, ширина, длина)!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }
        private void btnSelectPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Выберите новую фотографию";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        FileInfo fileInfo = new FileInfo(ofd.FileName);
                        double fileSizeMB = fileInfo.Length / (1024.0 * 1024.0); 

                        if (fileSizeMB > MaxPhotoSizeMB)
                        {
                            MessageBox.Show($"Размер фото не должен превышать {MaxPhotoSizeMB} МБ.\nВаш файл весит {fileSizeMB:F2} МБ.",
                                "Файл слишком большой", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return; 
                        }

                        selectedImageBytes = File.ReadAllBytes(ofd.FileName);

                        using (MemoryStream ms = new MemoryStream(selectedImageBytes))
                        {
                            pbPhoto.Image = Image.FromStream(ms);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка загрузки фото: " + ex.Message);
                    }
                }
            }
        }
        private void btnDeletePhoto_Click(object sender, EventArgs e)
        {
            // Если фото и так нет (уже стоит заглушка) - ничего не делаем
            if (selectedImageBytes == null)
            {
                MessageBox.Show("У этого товара и так нет фотографии.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Спрашиваем подтверждение
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите удалить фото товара?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Очищаем байты в памяти
                selectedImageBytes = null;

                // Ставим заглушку из ресурсов
                pbPhoto.Image = Properties.Resources.placeholder;

                MessageBox.Show("Фото удалено. Не забудьте нажать «Сохранить», чтобы применить изменения.",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        // Кнопка ОТМЕНА
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}