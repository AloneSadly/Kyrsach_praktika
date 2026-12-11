namespace KyrsachGR
{
    partial class UsersForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label lblProduct;

        // Новые элементы для легенды
        private System.Windows.Forms.Label lblAdminLegend;
        private System.Windows.Forms.Label lblManagerLegend;
        private System.Windows.Forms.Label lblSellerLegend;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UsersForm));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button3 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.lblAdminLegend = new System.Windows.Forms.Label();
            this.lblManagerLegend = new System.Windows.Forms.Label();
            this.lblSellerLegend = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(760, 437);
            this.dataGridView1.TabIndex = 55;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(12, 550);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(146, 46);
            this.button3.TabIndex = 56;
            this.button3.Text = "Выход";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(561, 550);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(211, 46);
            this.button1.TabIndex = 57;
            this.button1.Text = "Добавить ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(344, 550);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(211, 46);
            this.button2.TabIndex = 58;
            this.button2.Text = "Изменить";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Verdana", 9.75F);
            this.txtSearch.Location = new System.Drawing.Point(114, 467);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(241, 23);
            this.txtSearch.TabIndex = 60;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Verdana", 9.75F);
            this.lblSearch.Location = new System.Drawing.Point(12, 470);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(95, 16);
            this.lblSearch.TabIndex = 59;
            this.lblSearch.Text = "Поиск (ФИО)";
            // 
            // cmbProduct
            // 
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Font = new System.Drawing.Font("Verdana", 9.75F);
            this.cmbProduct.Location = new System.Drawing.Point(435, 467);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(241, 24);
            this.cmbProduct.TabIndex = 62;
            this.cmbProduct.SelectedIndexChanged += new System.EventHandler(this.cmbProduct_SelectedIndexChanged);
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Font = new System.Drawing.Font("Verdana", 9.75F);
            this.lblProduct.Location = new System.Drawing.Point(390, 470);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(38, 16);
            this.lblProduct.TabIndex = 61;
            this.lblProduct.Text = "Роль";
            // 
            // lblAdminLegend
            // 
            this.lblAdminLegend.AutoSize = true;
            this.lblAdminLegend.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblAdminLegend.ForeColor = System.Drawing.Color.Red;
            this.lblAdminLegend.Location = new System.Drawing.Point(12, 513);
            this.lblAdminLegend.Name = "lblAdminLegend";
            this.lblAdminLegend.Size = new System.Drawing.Size(135, 16);
            this.lblAdminLegend.TabIndex = 63;
            this.lblAdminLegend.Text = "■ Администратор";
            // 
            // lblManagerLegend
            // 
            this.lblManagerLegend.AutoSize = true;
            this.lblManagerLegend.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblManagerLegend.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.lblManagerLegend.Location = new System.Drawing.Point(175, 513);
            this.lblManagerLegend.Name = "lblManagerLegend";
            this.lblManagerLegend.Size = new System.Drawing.Size(100, 16);
            this.lblManagerLegend.TabIndex = 64;
            this.lblManagerLegend.Text = "■ Товаровед";
            // 
            // lblSellerLegend
            // 
            this.lblSellerLegend.AutoSize = true;
            this.lblSellerLegend.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSellerLegend.ForeColor = System.Drawing.Color.Green;
            this.lblSellerLegend.Location = new System.Drawing.Point(315, 513);
            this.lblSellerLegend.Name = "lblSellerLegend";
            this.lblSellerLegend.Size = new System.Drawing.Size(95, 16);
            this.lblSellerLegend.TabIndex = 65;
            this.lblSellerLegend.Text = "■ Продавец";
            // 
            // UsersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 610);
            this.ControlBox = false;
            this.Controls.Add(this.lblSellerLegend);
            this.Controls.Add(this.lblManagerLegend);
            this.Controls.Add(this.lblAdminLegend);
            this.Controls.Add(this.cmbProduct);
            this.Controls.Add(this.lblProduct);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UsersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Пользователи";
            this.Load += new System.EventHandler(this.UsersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}