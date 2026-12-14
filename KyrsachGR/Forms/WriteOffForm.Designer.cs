namespace KyrsachGR.Forms
{
    partial class WriteOffForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.ComboBox cmbReason;
        private System.Windows.Forms.Button btnAddToList;
        private System.Windows.Forms.DataGridView dgvWriteOffs;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnGenerateAct;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblUser;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblProduct = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.lblReason = new System.Windows.Forms.Label();
            this.cmbReason = new System.Windows.Forms.ComboBox();
            this.btnAddToList = new System.Windows.Forms.Button();
            this.dgvWriteOffs = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnGenerateAct = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvWriteOffs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Verdana", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTitle.Text = "Списание товаров";

            // lblUser
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Verdana", 9.75F);
            this.lblUser.Location = new System.Drawing.Point(15, 45);
            this.lblUser.Text = "Пользователь: ";

            // lblProduct
            this.lblProduct.Location = new System.Drawing.Point(15, 80); this.lblProduct.Text = "Товар:";
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Location = new System.Drawing.Point(100, 77); this.cmbProduct.Size = new System.Drawing.Size(400, 24);

            // lblQty
            this.lblQty.Location = new System.Drawing.Point(15, 115); this.lblQty.Text = "Кол-во:";
            this.numQty.Location = new System.Drawing.Point(100, 112); this.numQty.Size = new System.Drawing.Size(80, 23);
            this.numQty.Minimum = 1; this.numQty.Maximum = 10000;

            // lblReason
            this.lblReason.Location = new System.Drawing.Point(200, 115); this.lblReason.Text = "Причина:";
            this.cmbReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReason.Location = new System.Drawing.Point(270, 112); this.cmbReason.Size = new System.Drawing.Size(230, 24);
            this.cmbReason.Items.AddRange(new object[] { "Брак", "Порча", "Форс-мажор", "Истек срок годности" });

            // btnAddToList
            this.btnAddToList.BackColor = System.Drawing.Color.FromArgb(76, 175, 80); this.btnAddToList.ForeColor = System.Drawing.Color.White; this.btnAddToList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToList.Location = new System.Drawing.Point(520, 112); this.btnAddToList.Size = new System.Drawing.Size(130, 25);
            this.btnAddToList.Text = "Добавить в акт";
            this.btnAddToList.Click += new System.EventHandler(this.btnAddToList_Click);

            // dgvWriteOffs
            this.dgvWriteOffs.AllowUserToAddRows = false; this.dgvWriteOffs.AllowUserToDeleteRows = false;
            this.dgvWriteOffs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWriteOffs.Location = new System.Drawing.Point(15, 150); this.dgvWriteOffs.Size = new System.Drawing.Size(635, 250);
            this.dgvWriteOffs.ReadOnly = true; this.dgvWriteOffs.RowHeadersVisible = false;

            // lblTotal
            this.lblTotal.AutoSize = true; this.lblTotal.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(15, 415); this.lblTotal.Text = "Итого к списанию: 0.00 руб.";

            // btnGenerateAct
            this.btnGenerateAct.BackColor = System.Drawing.Color.FromArgb(52, 152, 219); this.btnGenerateAct.ForeColor = System.Drawing.Color.White; this.btnGenerateAct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateAct.Location = new System.Drawing.Point(400, 410); this.btnGenerateAct.Size = new System.Drawing.Size(150, 35);
            this.btnGenerateAct.Text = "Сформировать акт";
            this.btnGenerateAct.Click += new System.EventHandler(this.btnGenerateAct_Click);

            // btnCancel
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(158, 158, 158); this.btnCancel.ForeColor = System.Drawing.Color.White; this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Location = new System.Drawing.Point(560, 410); this.btnCancel.Size = new System.Drawing.Size(90, 35);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // Форма
            this.ClientSize = new System.Drawing.Size(680, 460);
            this.Controls.Add(this.lblTitle); this.Controls.Add(this.lblUser);
            this.Controls.Add(this.lblProduct); this.Controls.Add(this.cmbProduct);
            this.Controls.Add(this.lblQty); this.Controls.Add(this.numQty);
            this.Controls.Add(this.lblReason); this.Controls.Add(this.cmbReason);
            this.Controls.Add(this.btnAddToList);
            this.Controls.Add(this.dgvWriteOffs);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnGenerateAct); this.Controls.Add(this.btnCancel);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Списание товаров";
            this.Load += new System.EventHandler(this.WriteOffForm_Load);
            this.ResumeLayout(false);
        }
    }
}