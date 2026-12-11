using KyrsachGR.Scripts;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace KyrsachGR
{
    public partial class AddOrderForm : Form
    {
        private byte[] selectedImageBytes = null;
        private const int MaxPhotoSizeMB = 5;


        public AddOrderForm()
        {


            InitializeComponent();
            TextChange.TextChangeEdit(txtName);
            TextChange.NumberChange(txtStockQuantity);
            TextChange.NumberChangeText(txtWidth);
            TextChange.NumberChangeText(txtLength);
            TextChange.NumberChangeText(txtPrice);
        }

        private void AddOrderForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Загружаем Категории
                cmbCategory.DataSource = DbManager.GetCategories();
                cmbCategory.DisplayMember = "name";
                cmbCategory.ValueMember = "categ_id";

                // Загружаем Страны
                cmbCountry.DataSource = DbManager.GetCountries();
                cmbCountry.DisplayMember = "name";
                cmbCountry.ValueMember = "country_id";

                // Загружаем Материалы
                cmbMaterial.DataSource = DbManager.GetMaterials();
                cmbMaterial.DisplayMember = "name";
                cmbMaterial.ValueMember = "material_id";

                // Загружаем Цвета
                cmbColor.DataSource = DbManager.GetColors();
                cmbColor.DisplayMember = "name";
                cmbColor.ValueMember = "color_id";

                // Загружаем Шаблоны/Рисунки
                cmbPattern.DataSource = DbManager.GetPatterns();
                cmbPattern.DisplayMember = "name";
                cmbPattern.ValueMember = "pattern_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки справочников: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text) || cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Заполните обязательные поля (Название, Цена, Категория)!");
                return;
            }

            try
            {
                decimal price = Convert.ToDecimal(txtPrice.Text);
                int stock = string.IsNullOrEmpty(txtStockQuantity.Text) ? 0 : Convert.ToInt32(txtStockQuantity.Text);

                int catId = Convert.ToInt32(cmbCategory.SelectedValue);
                int countryId = Convert.ToInt32(cmbCountry.SelectedValue);
                int materialId = Convert.ToInt32(cmbMaterial.SelectedValue);
                int colorId = Convert.ToInt32(cmbColor.SelectedValue);
                int patternId = Convert.ToInt32(cmbPattern.SelectedValue);

                decimal w = string.IsNullOrEmpty(txtWidth.Text) ? 0 : Convert.ToDecimal(txtWidth.Text);
                decimal l = string.IsNullOrEmpty(txtLength.Text) ? 0 : Convert.ToDecimal(txtLength.Text);

                // ПРОВЕРКИ ПО ТЗ
                if (price < 300)
                {
                    MessageBox.Show("Цена не может быть меньше 300 руб.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (w < 0.5m)
                {
                    MessageBox.Show("Ширина не может быть меньше 0.5 м.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (l < 2.5m)
                {
                    MessageBox.Show("Длина не может быть меньше 2.5 м.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DbManager.AddProduct(
                    txtName.Text, txtDescription.Text, txtArticle.Text, txtManufacturer.Text,
                    w, l, price, stock, catId, materialId, colorId, countryId, patternId,
                    selectedImageBytes
                );

                MessageBox.Show("Товар успешно добавлен!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте правильность ввода чисел (цена, ширина, длина).");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ДОБАВЬ НОВЫЙ МЕТОД ДЛЯ УДАЛЕНИЯ ФОТО (и подпиши его на событие Click кнопки btnDeletePhoto)
        private void btnDeletePhoto_Click(object sender, EventArgs e)
        {

        }
        private void btnSelectPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Выберите фотографию товара";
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}