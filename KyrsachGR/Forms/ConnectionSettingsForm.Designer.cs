namespace KyrsachGR.Forms
{
    partial class ConnectionSettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblDatabase;
        private System.Windows.Forms.TextBox txtDatabase;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Button btnSaveAndConnect;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblServer = new System.Windows.Forms.Label();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblDatabase = new System.Windows.Forms.Label();
            this.txtDatabase = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.btnTest = new System.Windows.Forms.Button();
            this.btnSaveAndConnect = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Verdana", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTitle.Text = "Настройки подключения к БД";

            // lblServer и txtServer
            this.lblServer.Location = new System.Drawing.Point(15, 55); this.lblServer.Text = "Сервер (хост):";
            this.txtServer.Location = new System.Drawing.Point(150, 52); this.txtServer.Size = new System.Drawing.Size(200, 23);

            // lblPort и txtPort
            this.lblPort.Location = new System.Drawing.Point(15, 90); this.lblPort.Text = "Порт:";
            this.txtPort.Location = new System.Drawing.Point(150, 87); this.txtPort.Size = new System.Drawing.Size(200, 23);

            // lblDatabase и txtDatabase
            this.lblDatabase.Location = new System.Drawing.Point(15, 125); this.lblDatabase.Text = "База данных:";
            this.txtDatabase.Location = new System.Drawing.Point(150, 122); this.txtDatabase.Size = new System.Drawing.Size(200, 23);

            // lblUser и txtUser
            this.lblUser.Location = new System.Drawing.Point(15, 160); this.lblUser.Text = "Пользователь:";
            this.txtUser.Location = new System.Drawing.Point(150, 157); this.txtUser.Size = new System.Drawing.Size(200, 23);

            // lblPass и txtPass
            this.lblPass.Location = new System.Drawing.Point(15, 195); this.lblPass.Text = "Пароль:";
            this.txtPass.Location = new System.Drawing.Point(150, 192); this.txtPass.Size = new System.Drawing.Size(200, 23);
            this.txtPass.UseSystemPasswordChar = true;

            // btnTest
            this.btnTest.Location = new System.Drawing.Point(150, 235); this.btnTest.Size = new System.Drawing.Size(95, 30);
            this.btnTest.Text = "Проверить";
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);

            // btnSaveAndConnect
            this.btnSaveAndConnect.BackColor = System.Drawing.Color.FromArgb(76, 175, 80); this.btnSaveAndConnect.ForeColor = System.Drawing.Color.White; this.btnSaveAndConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveAndConnect.Location = new System.Drawing.Point(255, 235); this.btnSaveAndConnect.Size = new System.Drawing.Size(95, 30);
            this.btnSaveAndConnect.Text = "Сохранить";
            this.btnSaveAndConnect.Click += new System.EventHandler(this.btnSaveAndConnect_Click);

            // Форма
            this.ClientSize = new System.Drawing.Size(370, 290);
            this.Controls.Add(this.lblTitle); this.Controls.Add(this.lblServer); this.Controls.Add(this.txtServer);
            this.Controls.Add(this.lblPort); this.Controls.Add(this.txtPort);
            this.Controls.Add(this.lblDatabase); this.Controls.Add(this.txtDatabase);
            this.Controls.Add(this.lblUser); this.Controls.Add(this.txtUser);
            this.Controls.Add(this.lblPass); this.Controls.Add(this.txtPass);
            this.Controls.Add(this.btnTest); this.Controls.Add(this.btnSaveAndConnect);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Настройка подключения";
            this.ResumeLayout(false);
        }
    }
}