using KyrsachGR.Scripts;
using System;
using System.Data;
using System.Windows.Forms;

namespace KyrsachGR.Forms
{
    public partial class OrderDetailsForm : Form
    {
        private int _receiptId;
        private string _date;
        private string _seller;
        private string _customer;
        private string _status;
        private decimal _total;

        // Конструктор принимает данные из формы "Все заказы"
        public OrderDetailsForm(int receiptId, string date, string seller, string customer, decimal total, string status)
        {
            InitializeComponent();
            _receiptId = receiptId;
            _date = date;
            _seller = seller;
            _customer = customer;
            _total = total;
            _status = status;
        }

        private void OrderDetailsForm_Load(object sender, EventArgs e)
        {
            // Выводим шапку заказа
            lblOrderNum.Text = $"№ Заказа: {_receiptId}";
            lblDate.Text = $"Дата: {_date}";
            lblSeller.Text = $"Продавец: {_seller}";
            lblCustomer.Text = $"Клиент: {_customer} (Сумма: {_total:F2} руб.)";
            lblStatus.Text = $"Статус: {_status}";

            // Загружаем товары
            try
            {
                DataTable dt = DbManager.GetOrderItems(_receiptId);
                dgvItems.DataSource = dt;

                // Красиво настраиваем колонки
                if (dgvItems.Columns["Товар"] != null) dgvItems.Columns["Товар"].FillWeight = 50;
                if (dgvItems.Columns["Кол-во"] != null) dgvItems.Columns["Кол-во"].FillWeight = 15;
                if (dgvItems.Columns["Цена"] != null) dgvItems.Columns["Цена"].FillWeight = 15;
                if (dgvItems.Columns["Сумма"] != null) dgvItems.Columns["Сумма"].FillWeight = 20;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки состава заказа: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}