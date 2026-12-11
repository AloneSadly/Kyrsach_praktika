namespace KyrsachGR.Forms
{
    partial class AdminToolsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminToolsForm));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabBackup = new System.Windows.Forms.TabPage();
            this.btnRestoreDb = new System.Windows.Forms.Button();
            this.btnCreateBackup = new System.Windows.Forms.Button();
            this.dgvBackups = new System.Windows.Forms.DataGridView();
            this.tabExport = new System.Windows.Forms.TabPage();
            this.btnExportTable = new System.Windows.Forms.Button();
            this.cmbTables = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tpSettings = new System.Windows.Forms.TabPage();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.btnSaveConfig = new System.Windows.Forms.Button();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtDatabase = new System.Windows.Forms.TextBox();
            this.lblDatabase = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.lblServer = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabBackup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).BeginInit();
            this.tabExport.SuspendLayout();
            this.tpSettings.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabBackup);
            this.tabControl1.Controls.Add(this.tabExport);
            this.tabControl1.Controls.Add(this.tpSettings);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(600, 406);
            this.tabControl1.TabIndex = 0;
            // 
            // tabBackup
            // 
            this.tabBackup.BackColor = System.Drawing.Color.White;
            this.tabBackup.Controls.Add(this.btnRestoreDb);
            this.tabBackup.Controls.Add(this.btnCreateBackup);
            this.tabBackup.Controls.Add(this.dgvBackups);
            this.tabBackup.Location = new System.Drawing.Point(4, 25);
            this.tabBackup.Margin = new System.Windows.Forms.Padding(2);
            this.tabBackup.Name = "tabBackup";
            this.tabBackup.Padding = new System.Windows.Forms.Padding(2);
            this.tabBackup.Size = new System.Drawing.Size(592, 377);
            this.tabBackup.TabIndex = 0;
            this.tabBackup.Text = "Резервное копирование";
            // 
            // btnRestoreDb
            // 
            this.btnRestoreDb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnRestoreDb.FlatAppearance.BorderSize = 0;
            this.btnRestoreDb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestoreDb.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.btnRestoreDb.ForeColor = System.Drawing.Color.White;
            this.btnRestoreDb.Location = new System.Drawing.Point(210, 12);
            this.btnRestoreDb.Margin = new System.Windows.Forms.Padding(2);
            this.btnRestoreDb.Name = "btnRestoreDb";
            this.btnRestoreDb.Size = new System.Drawing.Size(188, 28);
            this.btnRestoreDb.TabIndex = 2;
            this.btnRestoreDb.Text = "Восстановить БД из SQL";
            this.btnRestoreDb.UseVisualStyleBackColor = false;
            this.btnRestoreDb.Click += new System.EventHandler(this.btnRestoreDb_Click);
            // 
            // btnCreateBackup
            // 
            this.btnCreateBackup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnCreateBackup.FlatAppearance.BorderSize = 0;
            this.btnCreateBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateBackup.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.btnCreateBackup.ForeColor = System.Drawing.Color.White;
            this.btnCreateBackup.Location = new System.Drawing.Point(8, 12);
            this.btnCreateBackup.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateBackup.Name = "btnCreateBackup";
            this.btnCreateBackup.Size = new System.Drawing.Size(188, 28);
            this.btnCreateBackup.TabIndex = 1;
            this.btnCreateBackup.Text = "Создать резервную копию (CSV)";
            this.btnCreateBackup.UseVisualStyleBackColor = false;
            this.btnCreateBackup.Click += new System.EventHandler(this.btnCreateBackup_Click);
            // 
            // dgvBackups
            // 
            this.dgvBackups.AllowUserToAddRows = false;
            this.dgvBackups.AllowUserToDeleteRows = false;
            this.dgvBackups.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBackups.BackgroundColor = System.Drawing.Color.White;
            this.dgvBackups.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBackups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBackups.Location = new System.Drawing.Point(8, 49);
            this.dgvBackups.Margin = new System.Windows.Forms.Padding(2);
            this.dgvBackups.Name = "dgvBackups";
            this.dgvBackups.ReadOnly = true;
            this.dgvBackups.RowHeadersVisible = false;
            this.dgvBackups.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBackups.Size = new System.Drawing.Size(578, 317);
            this.dgvBackups.TabIndex = 0;
            // 
            // tabExport
            // 
            this.tabExport.BackColor = System.Drawing.Color.White;
            this.tabExport.Controls.Add(this.btnExportTable);
            this.tabExport.Controls.Add(this.cmbTables);
            this.tabExport.Controls.Add(this.label1);
            this.tabExport.Location = new System.Drawing.Point(4, 25);
            this.tabExport.Margin = new System.Windows.Forms.Padding(2);
            this.tabExport.Name = "tabExport";
            this.tabExport.Padding = new System.Windows.Forms.Padding(2);
            this.tabExport.Size = new System.Drawing.Size(592, 377);
            this.tabExport.TabIndex = 1;
            this.tabExport.Text = "Экспорт таблиц";
            // 
            // btnExportTable
            // 
            this.btnExportTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnExportTable.FlatAppearance.BorderSize = 0;
            this.btnExportTable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportTable.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportTable.ForeColor = System.Drawing.Color.White;
            this.btnExportTable.Location = new System.Drawing.Point(25, 94);
            this.btnExportTable.Margin = new System.Windows.Forms.Padding(2);
            this.btnExportTable.Name = "btnExportTable";
            this.btnExportTable.Size = new System.Drawing.Size(135, 32);
            this.btnExportTable.TabIndex = 2;
            this.btnExportTable.Text = "Экспорт в CSV";
            this.btnExportTable.UseVisualStyleBackColor = false;
            this.btnExportTable.Click += new System.EventHandler(this.btnExportTable_Click);
            // 
            // cmbTables
            // 
            this.cmbTables.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTables.Font = new System.Drawing.Font("Verdana", 9.75F);
            this.cmbTables.FormattingEnabled = true;
            this.cmbTables.Location = new System.Drawing.Point(175, 36);
            this.cmbTables.Margin = new System.Windows.Forms.Padding(2);
            this.cmbTables.Name = "cmbTables";
            this.cmbTables.Size = new System.Drawing.Size(188, 24);
            this.cmbTables.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 9.75F);
            this.label1.Location = new System.Drawing.Point(22, 39);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Выберите таблицу:";
            // 
            // tpSettings
            // 
            this.tpSettings.BackColor = System.Drawing.Color.White;
            this.tpSettings.Controls.Add(this.btnTestConnection);
            this.tpSettings.Controls.Add(this.btnSaveConfig);
            this.tpSettings.Controls.Add(this.txtPass);
            this.tpSettings.Controls.Add(this.lblPass);
            this.tpSettings.Controls.Add(this.txtUser);
            this.tpSettings.Controls.Add(this.lblUser);
            this.tpSettings.Controls.Add(this.txtDatabase);
            this.tpSettings.Controls.Add(this.lblDatabase);
            this.tpSettings.Controls.Add(this.txtPort);
            this.tpSettings.Controls.Add(this.lblPort);
            this.tpSettings.Controls.Add(this.txtServer);
            this.tpSettings.Controls.Add(this.lblServer);
            this.tpSettings.Location = new System.Drawing.Point(4, 25);
            this.tpSettings.Margin = new System.Windows.Forms.Padding(2);
            this.tpSettings.Name = "tpSettings";
            this.tpSettings.Padding = new System.Windows.Forms.Padding(2);
            this.tpSettings.Size = new System.Drawing.Size(592, 377);
            this.tpSettings.TabIndex = 2;
            this.tpSettings.Text = "Настройки БД";
            // 
            // btnTestConnection
            // 
            this.btnTestConnection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnTestConnection.FlatAppearance.BorderSize = 0;
            this.btnTestConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestConnection.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.btnTestConnection.ForeColor = System.Drawing.Color.White;
            this.btnTestConnection.Location = new System.Drawing.Point(300, 203);
            this.btnTestConnection.Margin = new System.Windows.Forms.Padding(2);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(135, 32);
            this.btnTestConnection.TabIndex = 11;
            this.btnTestConnection.Text = "Проверить соединение";
            this.btnTestConnection.UseVisualStyleBackColor = false;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
            // 
            // btnSaveConfig
            // 
            this.btnSaveConfig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnSaveConfig.FlatAppearance.BorderSize = 0;
            this.btnSaveConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveConfig.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveConfig.ForeColor = System.Drawing.Color.White;
            this.btnSaveConfig.Location = new System.Drawing.Point(150, 203);
            this.btnSaveConfig.Margin = new System.Windows.Forms.Padding(2);
            this.btnSaveConfig.Name = "btnSaveConfig";
            this.btnSaveConfig.Size = new System.Drawing.Size(135, 32);
            this.btnSaveConfig.TabIndex = 10;
            this.btnSaveConfig.Text = "Сохранить настройки";
            this.btnSaveConfig.UseVisualStyleBackColor = false;
            this.btnSaveConfig.Click += new System.EventHandler(this.btnSaveConfig_Click);
            // 
            // txtPass
            // 
            this.txtPass.Font = new System.Drawing.Font("Verdana", 9F);
            this.txtPass.Location = new System.Drawing.Point(249, 157);
            this.txtPass.Margin = new System.Windows.Forms.Padding(2);
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(188, 22);
            this.txtPass.TabIndex = 9;
            this.txtPass.UseSystemPasswordChar = true;
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblPass.Location = new System.Drawing.Point(137, 159);
            this.lblPass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(59, 14);
            this.lblPass.TabIndex = 8;
            this.lblPass.Text = "Пароль:";
            // 
            // txtUser
            // 
            this.txtUser.Font = new System.Drawing.Font("Verdana", 9F);
            this.txtUser.Location = new System.Drawing.Point(249, 125);
            this.txtUser.Margin = new System.Windows.Forms.Padding(2);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(188, 22);
            this.txtUser.TabIndex = 7;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblUser.Location = new System.Drawing.Point(137, 127);
            this.lblUser.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(101, 14);
            this.lblUser.TabIndex = 6;
            this.lblUser.Text = "Пользователь:";
            // 
            // txtDatabase
            // 
            this.txtDatabase.Font = new System.Drawing.Font("Verdana", 9F);
            this.txtDatabase.Location = new System.Drawing.Point(249, 92);
            this.txtDatabase.Margin = new System.Windows.Forms.Padding(2);
            this.txtDatabase.Name = "txtDatabase";
            this.txtDatabase.Size = new System.Drawing.Size(188, 22);
            this.txtDatabase.TabIndex = 5;
            // 
            // lblDatabase
            // 
            this.lblDatabase.AutoSize = true;
            this.lblDatabase.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblDatabase.Location = new System.Drawing.Point(137, 95);
            this.lblDatabase.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDatabase.Name = "lblDatabase";
            this.lblDatabase.Size = new System.Drawing.Size(94, 14);
            this.lblDatabase.TabIndex = 4;
            this.lblDatabase.Text = "База данных:";
            // 
            // txtPort
            // 
            this.txtPort.Font = new System.Drawing.Font("Verdana", 9F);
            this.txtPort.Location = new System.Drawing.Point(249, 60);
            this.txtPort.Margin = new System.Windows.Forms.Padding(2);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(188, 22);
            this.txtPort.TabIndex = 3;
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblPort.Location = new System.Drawing.Point(137, 62);
            this.lblPort.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(44, 14);
            this.lblPort.TabIndex = 2;
            this.lblPort.Text = "Порт:";
            // 
            // txtServer
            // 
            this.txtServer.Font = new System.Drawing.Font("Verdana", 9F);
            this.txtServer.Location = new System.Drawing.Point(249, 27);
            this.txtServer.Margin = new System.Windows.Forms.Padding(2);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(188, 22);
            this.txtServer.TabIndex = 1;
            // 
            // lblServer
            // 
            this.lblServer.AutoSize = true;
            this.lblServer.Font = new System.Drawing.Font("Verdana", 9F);
            this.lblServer.Location = new System.Drawing.Point(137, 29);
            this.lblServer.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(103, 14);
            this.lblServer.TabIndex = 0;
            this.lblServer.Text = "Сервер (Host):";
            // 
            // AdminToolsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 406);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AdminToolsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спец. возможности БД";
            this.tabControl1.ResumeLayout(false);
            this.tabBackup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).EndInit();
            this.tabExport.ResumeLayout(false);
            this.tabExport.PerformLayout();
            this.tpSettings.ResumeLayout(false);
            this.tpSettings.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabBackup;
        private System.Windows.Forms.TabPage tabExport;
        private System.Windows.Forms.TabPage tpSettings;

        private System.Windows.Forms.Button btnRestoreDb;
        private System.Windows.Forms.Button btnCreateBackup;
        private System.Windows.Forms.DataGridView dgvBackups;
        private System.Windows.Forms.Button btnExportTable;
        private System.Windows.Forms.ComboBox cmbTables;
        private System.Windows.Forms.Label label1;

        private System.Windows.Forms.Button btnTestConnection;
        private System.Windows.Forms.Button btnSaveConfig;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtDatabase;
        private System.Windows.Forms.Label lblDatabase;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label lblServer;
    }
}