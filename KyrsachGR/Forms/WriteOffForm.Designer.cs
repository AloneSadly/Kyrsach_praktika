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
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWriteOffs)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Verdana", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(212, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Списание товаров";
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Verdana", 9.75F);
            this.lblUser.Location = new System.Drawing.Point(15, 45);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(112, 16);
            this.lblUser.TabIndex = 1;
            this.lblUser.Text = "Пользователь: ";
            // 
            // lblProduct
            // 
            this.lblProduct.Location = new System.Drawing.Point(15, 80);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(100, 23);
            this.lblProduct.TabIndex = 2;
            this.lblProduct.Text = "Товар:";
            // 
            // cmbProduct
            // 
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Location = new System.Drawing.Point(121, 77);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(400, 21);
            this.cmbProduct.TabIndex = 3;
            // 
            // lblQty
            // 
            this.lblQty.Location = new System.Drawing.Point(15, 115);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(100, 23);
            this.lblQty.TabIndex = 4;
            this.lblQty.Text = "Кол-во:";
            // 
            // numQty
            // 
            this.numQty.Location = new System.Drawing.Point(121, 113);
            this.numQty.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQty.Name = "numQty";
            this.numQty.Size = new System.Drawing.Size(80, 20);
            this.numQty.TabIndex = 5;
            this.numQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblReason
            // 
            this.lblReason.Location = new System.Drawing.Point(207, 112);
            this.lblReason.Name = "lblReason";
            this.lblReason.Size = new System.Drawing.Size(93, 23);
            this.lblReason.TabIndex = 6;
            this.lblReason.Text = "Причина:";
            // 
            // cmbReason
            // 
            this.cmbReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReason.Items.AddRange(new object[] {
            "Брак",
            "Порча",
            "Форс-мажор",
            "Истек срок годности"});
            this.cmbReason.Location = new System.Drawing.Point(306, 112);
            this.cmbReason.Name = "cmbReason";
            this.cmbReason.Size = new System.Drawing.Size(201, 21);
            this.cmbReason.TabIndex = 7;
            // 
            // btnAddToList
            // 
            this.btnAddToList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnAddToList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToList.ForeColor = System.Drawing.Color.White;
            this.btnAddToList.Location = new System.Drawing.Point(520, 112);
            this.btnAddToList.Name = "btnAddToList";
            this.btnAddToList.Size = new System.Drawing.Size(130, 25);
            this.btnAddToList.TabIndex = 8;
            this.btnAddToList.Text = "Добавить в акт";
            this.btnAddToList.UseVisualStyleBackColor = false;
            this.btnAddToList.Click += new System.EventHandler(this.btnAddToList_Click);
            // 
            // dgvWriteOffs
            // 
            this.dgvWriteOffs.AllowUserToAddRows = false;
            this.dgvWriteOffs.AllowUserToDeleteRows = false;
            this.dgvWriteOffs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWriteOffs.Location = new System.Drawing.Point(15, 150);
            this.dgvWriteOffs.Name = "dgvWriteOffs";
            this.dgvWriteOffs.ReadOnly = true;
            this.dgvWriteOffs.RowHeadersVisible = false;
            this.dgvWriteOffs.Size = new System.Drawing.Size(635, 250);
            this.dgvWriteOffs.TabIndex = 9;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(15, 415);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(261, 18);
            this.lblTotal.TabIndex = 10;
            this.lblTotal.Text = "Итого к списанию: 0.00 руб.";
            // 
            // btnGenerateAct
            // 
            this.btnGenerateAct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnGenerateAct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateAct.ForeColor = System.Drawing.Color.White;
            this.btnGenerateAct.Location = new System.Drawing.Point(400, 410);
            this.btnGenerateAct.Name = "btnGenerateAct";
            this.btnGenerateAct.Size = new System.Drawing.Size(150, 35);
            this.btnGenerateAct.TabIndex = 11;
            this.btnGenerateAct.Text = "Сформировать акт";
            this.btnGenerateAct.UseVisualStyleBackColor = false;
            this.btnGenerateAct.Click += new System.EventHandler(this.btnGenerateAct_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(560, 410);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 35);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // WriteOffForm
            // 
            this.ClientSize = new System.Drawing.Size(680, 460);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.lblProduct);
            this.Controls.Add(this.cmbProduct);
            this.Controls.Add(this.lblQty);
            this.Controls.Add(this.numQty);
            this.Controls.Add(this.lblReason);
            this.Controls.Add(this.cmbReason);
            this.Controls.Add(this.btnAddToList);
            this.Controls.Add(this.dgvWriteOffs);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnGenerateAct);
            this.Controls.Add(this.btnCancel);
            this.Name = "WriteOffForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Списание товаров";
            this.Load += new System.EventHandler(this.WriteOffForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWriteOffs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}