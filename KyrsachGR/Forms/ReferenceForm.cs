using KyrsachGR.Scripts;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace KyrsachGR.Forms
{
    public partial class ReferenceForm : Form
    {
        private ContextMenuStrip contextMenu;
        private ToolStripMenuItem deleteMenuItem;

        public ReferenceForm()
        {
            InitializeComponent();
            SetupContextMenu();

            // 1. Подписываемся на переключение вкладок
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;

            // 2. Подписываемся на изменение текста во всех полях (для "живого" поиска)
            txtCountryName.TextChanged += (s, e) => LoadDataForTab(tpCountry);
            textBox1.TextChanged += (s, e) => LoadDataForTab(tpMaterial);
            textBox3.TextChanged += (s, e) => LoadDataForTab(tpCategory);
            textBox4.TextChanged += (s, e) => LoadDataForTab(tpColor);
            textBox5.TextChanged += (s, e) => LoadDataForTab(tpPattern);

            TextChange.TextChangeEdit(txtCountryName);
            TextChange.TextChangeEdit(textBox1);
            TextChange.TextChangeEdit(textBox3);
            TextChange.TextChangeEdit(textBox4);
            TextChange.TextChangeEdit(textBox5);

        }

        private void ReferenceForm_Load(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab != null)
            {
                LoadDataForTab(tabControl.SelectedTab);
            }
        }

        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDataForTab(tabControl.SelectedTab);
        }

        private void SetupContextMenu()
        {
            contextMenu = new ContextMenuStrip();
            deleteMenuItem = new ToolStripMenuItem("Удалить запись");
            deleteMenuItem.Click += DeleteMenuItem_Click;
            contextMenu.Items.Add(deleteMenuItem);

            dgvCountry.ContextMenuStrip = contextMenu;
            dataGridView1.ContextMenuStrip = contextMenu;
            dataGridView2.ContextMenuStrip = contextMenu;
            dataGridView3.ContextMenuStrip = contextMenu;
            dataGridView4.ContextMenuStrip = contextMenu;
        }

        private void LoadDataForTab(TabPage tab)
        {
            if (tab == null) return;

            try
            {
                // В зависимости от активной вкладки берем текст из ее поля
                if (tab == tpCountry)
                {
                    string searchText = txtCountryName.Text.Trim();
                    dgvCountry.DataSource = DbManager.GetReferenceData("country", "name", "country_id", searchText);
                    SetupGridColumns(dgvCountry, "country_id");
                    ApplyConditionalFormatting(dgvCountry);
                }
                else if (tab == tpMaterial)
                {
                    string searchText = textBox1.Text.Trim();
                    dataGridView1.DataSource = DbManager.GetReferenceData("material", "name", "material_id", searchText);
                    SetupGridColumns(dataGridView1, "material_id");
                    ApplyConditionalFormatting(dataGridView1);
                }
                else if (tab == tpCategory)
                {
                    string searchText = textBox3.Text.Trim();
                    dataGridView2.DataSource = DbManager.GetReferenceData("categories", "name", "categ_id", searchText);
                    SetupGridColumns(dataGridView2, "categ_id");
                    ApplyConditionalFormatting(dataGridView2);
                }
                else if (tab == tpColor)
                {
                    string searchText = textBox4.Text.Trim();
                    dataGridView3.DataSource = DbManager.GetReferenceData("color", "name", "color_id", searchText);
                    SetupGridColumns(dataGridView3, "color_id");
                    ApplyConditionalFormatting(dataGridView3);
                }
                else if (tab == tpPattern)
                {
                    string searchText = textBox5.Text.Trim();
                    dataGridView4.DataSource = DbManager.GetReferenceData("pattern", "name", "pattern_id", searchText);
                    SetupGridColumns(dataGridView4, "pattern_id");
                    ApplyConditionalFormatting(dataGridView4);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupGridColumns(DataGridView dgv, string idColumnName)
        {
            if (dgv.Columns[idColumnName] != null)
            {
                dgv.Columns[idColumnName].Visible = false;
            }

            if (dgv.Columns["name"] != null)
            {
                dgv.Columns["name"].HeaderText = "Название";
                dgv.Columns["name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void ApplyConditionalFormatting(DataGridView dgv)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells["name"] != null && (row.Cells["name"].Value == DBNull.Value || string.IsNullOrEmpty(row.Cells["name"].Value.ToString())))
                {
                    row.DefaultCellStyle.BackColor = Color.LightGray;
                    row.DefaultCellStyle.ForeColor = Color.DarkGray;
                }
                else
                {
                    if (row.Index % 2 == 0) row.DefaultCellStyle.BackColor = Color.White;
                    else row.DefaultCellStyle.BackColor = Color.WhiteSmoke;
                }
            }
        }

        private void DeleteMenuItem_Click(object sender, EventArgs e)
        {
            DataGridView activeDgv = null;
            TabPage activeTab = tabControl.SelectedTab;

            if (activeTab == tpCountry) activeDgv = dgvCountry;
            else if (activeTab == tpMaterial) activeDgv = dataGridView1;
            else if (activeTab == tpCategory) activeDgv = dataGridView2;
            else if (activeTab == tpColor) activeDgv = dataGridView3;
            else if (activeTab == tpPattern) activeDgv = dataGridView4;

            if (activeDgv == null || activeDgv.SelectedRows.Count == 0) return;

            DataGridViewRow row = activeDgv.SelectedRows[0];
            string itemName = row.Cells["name"].Value?.ToString() ?? "эту запись";
            int itemId = 0;

            string tableName = "";
            string idColumn = "";

            if (activeTab == tpCountry) { tableName = "country"; idColumn = "country_id"; }
            else if (activeTab == tpMaterial) { tableName = "material"; idColumn = "material_id"; }
            else if (activeTab == tpCategory) { tableName = "categories"; idColumn = "categ_id"; }
            else if (activeTab == tpColor) { tableName = "color"; idColumn = "color_id"; }
            else if (activeTab == tpPattern) { tableName = "pattern"; idColumn = "pattern_id"; }

            try
            {
                itemId = Convert.ToInt32(row.Cells[idColumn].Value);
            }
            catch
            {
                MessageBox.Show("Не удалось получить ID записи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить '{itemName}'?\nЭто действие нельзя отменить.",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DbManager.DeleteReferenceItem(tableName, idColumn, itemId);
                    MessageBox.Show("Запись успешно удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataForTab(activeTab);
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("foreign key"))
                        MessageBox.Show("Невозможно удалить запись, так как она используется в карточках товаров!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                        MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ============================================================
        // ВКЛАДКА "СТРАНЫ" (tpCountry)
        // ============================================================
        private void button2_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddReferenceForm("country", "name"))
            {
                if (addForm.ShowDialog() == DialogResult.OK) LoadDataForTab(tpCountry);
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (dgvCountry.SelectedRows.Count == 0) { MessageBox.Show("Выберите запись для изменения!", "Внимание"); return; }
            int id = Convert.ToInt32(dgvCountry.SelectedRows[0].Cells["country_id"].Value);
            string name = dgvCountry.SelectedRows[0].Cells["name"].Value.ToString();
            using (var editForm = new EditReferenceForm("country", "country_id", id, "name", name))
            {
                if (editForm.ShowDialog() == DialogResult.OK) LoadDataForTab(tpCountry);
            }
        }

        // ============================================================
        // ВКЛАДКА "МАТЕРИАЛЫ" (tpMaterial)
        // ============================================================
        private void button4_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddReferenceForm("material", "name"))
            {
                if (addForm.ShowDialog() == DialogResult.OK) LoadDataForTab(tpMaterial);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) { MessageBox.Show("Выберите запись для изменения!", "Внимание"); return; }
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["material_id"].Value);
            string name = dataGridView1.SelectedRows[0].Cells["name"].Value.ToString();
            using (var editForm = new EditReferenceForm("material", "material_id", id, "name", name))
            {
                if (editForm.ShowDialog() == DialogResult.OK) LoadDataForTab(tpMaterial);
            }
        }

        // ============================================================
        // ВКЛАДКА "КАТЕГОРИИ" (tpCategory)
        // ============================================================
        private void button7_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddReferenceForm("categories", "name"))
            {
                if (addForm.ShowDialog() == DialogResult.OK) LoadDataForTab(tpCategory);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count == 0) { MessageBox.Show("Выберите запись для изменения!", "Внимание"); return; }
            int id = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["categ_id"].Value);
            string name = dataGridView2.SelectedRows[0].Cells["name"].Value.ToString();
            using (var editForm = new EditReferenceForm("categories", "categ_id", id, "name", name))
            {
                if (editForm.ShowDialog() == DialogResult.OK) LoadDataForTab(tpCategory);
            }
        }

        // ============================================================
        // ВКЛАДКА "ЦВЕТА" (tpColor)
        // ============================================================
        private void button10_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddReferenceForm("color", "name"))
            {
                if (addForm.ShowDialog() == DialogResult.OK) LoadDataForTab(tpColor);
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (dataGridView3.SelectedRows.Count == 0) { MessageBox.Show("Выберите запись для изменения!", "Внимание"); return; }
            int id = Convert.ToInt32(dataGridView3.SelectedRows[0].Cells["color_id"].Value);
            string name = dataGridView3.SelectedRows[0].Cells["name"].Value.ToString();
            using (var editForm = new EditReferenceForm("color", "color_id", id, "name", name))
            {
                if (editForm.ShowDialog() == DialogResult.OK) LoadDataForTab(tpColor);
            }
        }

        // ============================================================
        // ВКЛАДКА "ШАБЛОНЫ" (tpPattern)
        // ============================================================
        private void button13_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddReferenceForm("pattern", "name"))
            {
                if (addForm.ShowDialog() == DialogResult.OK) LoadDataForTab(tpPattern);
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (dataGridView4.SelectedRows.Count == 0) { MessageBox.Show("Выберите запись для изменения!", "Внимание"); return; }
            int id = Convert.ToInt32(dataGridView4.SelectedRows[0].Cells["pattern_id"].Value);
            string name = dataGridView4.SelectedRows[0].Cells["name"].Value.ToString();
            using (var editForm = new EditReferenceForm("pattern", "pattern_id", id, "name", name))
            {
                if (editForm.ShowDialog() == DialogResult.OK) LoadDataForTab(tpPattern);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}