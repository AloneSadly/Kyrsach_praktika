namespace KyrsachGR
{
    partial class AccountingForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelBottom;

        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label4;

        private System.Windows.Forms.Button button15;
        private System.Windows.Forms.Button button14;
        private System.Windows.Forms.Button button13;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;

        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.Button btnPrevPage;
        private System.Windows.Forms.Button btnNextPage;

        // НОВЫЕ ЭЛЕМЕНТЫ (Легенда)
        private System.Windows.Forms.Label lblLegendRed;
        private System.Windows.Forms.Label lblLegendYellow;
        private System.Windows.Forms.Label lblLegendGreen;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AccountingForm));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panelTop = new System.Windows.Forms.Panel();
            this.button7 = new System.Windows.Forms.Button();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panelBottom = new System.Windows.Forms.Panel();

            // Новые элементы
            this.lblLegendRed = new System.Windows.Forms.Label();
            this.lblLegendYellow = new System.Windows.Forms.Label();
            this.lblLegendGreen = new System.Windows.Forms.Label();

            this.btnNextPage = new System.Windows.Forms.Button();
            this.btnPrevPage = new System.Windows.Forms.Button();
            this.lblPageInfo = new System.Windows.Forms.Label();
            this.button13 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panelTop.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();

            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 60);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1008, 589); // Высота уменьшилась из-за панели
            this.dataGridView1.TabIndex = 0;

            // 
            // panelTop (Фильтры)
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.button7);
            this.panelTop.Controls.Add(this.comboBox2);
            this.panelTop.Controls.Add(this.label9);
            this.panelTop.Controls.Add(this.comboBox1);
            this.panelTop.Controls.Add(this.label5);
            this.panelTop.Controls.Add(this.textBox2);
            this.panelTop.Controls.Add(this.label4);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1008, 60);
            this.panelTop.TabIndex = 1;

            this.button7.Location = new System.Drawing.Point(723, 15); this.button7.Name = "button7"; this.button7.Size = new System.Drawing.Size(120, 26); this.button7.TabIndex = 0; this.button7.Text = "Очистить"; this.button7.Click += new System.EventHandler(this.button7_Click);
            this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.comboBox2.Location = new System.Drawing.Point(588, 16); this.comboBox2.Name = "comboBox2"; this.comboBox2.Size = new System.Drawing.Size(120, 24); this.comboBox2.TabIndex = 1; this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            this.label9.AutoSize = true; this.label9.Location = new System.Drawing.Point(522, 19); this.label9.Name = "label9"; this.label9.Size = new System.Drawing.Size(60, 16); this.label9.TabIndex = 2; this.label9.Text = "Статус:";
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.comboBox1.Location = new System.Drawing.Point(381, 16); this.comboBox1.Name = "comboBox1"; this.comboBox1.Size = new System.Drawing.Size(130, 24); this.comboBox1.TabIndex = 3; this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            this.label5.AutoSize = true; this.label5.Location = new System.Drawing.Point(282, 19); this.label5.Name = "label5"; this.label5.Size = new System.Drawing.Size(93, 16); this.label5.TabIndex = 4; this.label5.Text = "Сортировка:";
            this.textBox2.Location = new System.Drawing.Point(70, 17); this.textBox2.MaxLength = 200; this.textBox2.Name = "textBox2"; this.textBox2.Size = new System.Drawing.Size(206, 23); this.textBox2.TabIndex = 5; this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            this.label4.AutoSize = true; this.label4.Location = new System.Drawing.Point(15, 20); this.label4.Name = "label4"; this.label4.Size = new System.Drawing.Size(54, 16); this.label4.TabIndex = 6; this.label4.Text = "Поиск:";

            // 
            // panelBottom (Кнопки и Легенда)
            // 
            this.panelBottom.BackColor = System.Drawing.Color.White;
            this.panelBottom.Controls.Add(this.lblLegendGreen);
            this.panelBottom.Controls.Add(this.lblLegendYellow);
            this.panelBottom.Controls.Add(this.lblLegendRed);
            this.panelBottom.Controls.Add(this.btnNextPage);
            this.panelBottom.Controls.Add(this.btnPrevPage);
            this.panelBottom.Controls.Add(this.lblPageInfo);
            this.panelBottom.Controls.Add(this.button13);
            this.panelBottom.Controls.Add(this.button2);
            this.panelBottom.Controls.Add(this.button15);
            this.panelBottom.Controls.Add(this.button14);
            this.panelBottom.Controls.Add(this.button1);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 649);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1008, 80); // Высота увеличена до 80
            this.panelBottom.TabIndex = 2;

            // 
            // ЛЕГЕНДА (внизу панели)
            // 
            this.lblLegendRed.AutoSize = true;
            this.lblLegendRed.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblLegendRed.ForeColor = System.Drawing.Color.Red;
            this.lblLegendRed.Location = new System.Drawing.Point(15, 55);
            this.lblLegendRed.Text = "■ Нет в наличии";

            this.lblLegendYellow.AutoSize = true;
            this.lblLegendYellow.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblLegendYellow.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.lblLegendYellow.Location = new System.Drawing.Point(160, 55);
            this.lblLegendYellow.Text = "■ Мало (менее 10)";

            this.lblLegendGreen.AutoSize = true;
            this.lblLegendGreen.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblLegendGreen.ForeColor = System.Drawing.Color.Green;
            this.lblLegendGreen.Location = new System.Drawing.Point(330, 55);
            this.lblLegendGreen.Text = "■ Достаточно (10 и более)";

            // 
            // Кнопки навигации и пагинации
            // 
            this.btnNextPage.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold); this.btnNextPage.Location = new System.Drawing.Point(320, 15); this.btnNextPage.Name = "btnNextPage"; this.btnNextPage.Size = new System.Drawing.Size(35, 30); this.btnNextPage.TabIndex = 0; this.btnNextPage.Text = ">"; this.btnNextPage.Click += new System.EventHandler(this.btnNextPage_Click);
            this.btnPrevPage.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold); this.btnPrevPage.Location = new System.Drawing.Point(130, 15); this.btnPrevPage.Name = "btnPrevPage"; this.btnPrevPage.Size = new System.Drawing.Size(35, 30); this.btnPrevPage.TabIndex = 1; this.btnPrevPage.Text = "<"; this.btnPrevPage.Click += new System.EventHandler(this.btnPrevPage_Click);
            this.lblPageInfo.AutoSize = true; this.lblPageInfo.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold); this.lblPageInfo.Location = new System.Drawing.Point(175, 22); this.lblPageInfo.Name = "lblPageInfo"; this.lblPageInfo.Size = new System.Drawing.Size(144, 17); this.lblPageInfo.TabIndex = 2; this.lblPageInfo.Text = "Страница: 1 из 1";

            // 
            // Кнопки действий
            // 
            this.button13.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right))); this.button13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80))))); this.button13.FlatAppearance.BorderSize = 0; this.button13.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.button13.ForeColor = System.Drawing.Color.White; this.button13.Location = new System.Drawing.Point(870, 15); this.button13.Name = "button13"; this.button13.Size = new System.Drawing.Size(120, 30); this.button13.TabIndex = 3; this.button13.Text = "Добавить"; this.button13.UseVisualStyleBackColor = false; this.button13.Click += new System.EventHandler(this.button13_Click);
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right))); this.button2.Location = new System.Drawing.Point(758, 15); this.button2.Name = "button2"; this.button2.Size = new System.Drawing.Size(105, 30); this.button2.TabIndex = 4; this.button2.Text = "Изменить"; this.button2.Click += new System.EventHandler(this.button2_Click);
            this.button15.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right))); this.button15.Location = new System.Drawing.Point(646, 15); this.button15.Name = "button15"; this.button15.Size = new System.Drawing.Size(105, 30); this.button15.TabIndex = 5; this.button15.Text = "Экспорт CSV"; this.button15.Click += new System.EventHandler(this.button15_Click);
            this.button14.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right))); this.button14.Location = new System.Drawing.Point(534, 15); this.button14.Name = "button14"; this.button14.Size = new System.Drawing.Size(105, 30); this.button14.TabIndex = 6; this.button14.Text = "Импорт CSV"; this.button14.Click += new System.EventHandler(this.button14_Click);
            this.button1.Location = new System.Drawing.Point(15, 15); this.button1.Name = "button1"; this.button1.Size = new System.Drawing.Size(90, 30); this.button1.TabIndex = 7; this.button1.Text = "Выход"; this.button1.Click += new System.EventHandler(this.button1_Click);

            // 
            // AccountingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1008, 729);
            this.ControlBox = false;
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelBottom);
            this.Font = new System.Drawing.Font("Verdana", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(850, 510);
            this.Name = "AccountingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Учет товаров";
            this.Load += new System.EventHandler(this.AccountingForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}