using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DemoApp.Data;
using DemoApp.VisualElements;

namespace DemoApp.Forms
{
    public partial class OrdersForm : Form
    {
        private AuthForm _authForm;
        private ProductsForm _productsForm;
        private OrderRepository _repo = new OrderRepository();
        private bool isLogout = false;
        private bool isSwitchToProducts = false;

        public OrdersForm(AuthForm authForm, ProductsForm productsForm)
        {
            InitializeComponent();

            _authForm = authForm;
            _productsForm = productsForm;
        }

        private void LoadOrders()
        {
            fLPanelOrders.Controls.Clear();
            var orders = _repo.GetAll();
            var points = _repo.GetPoints();

            foreach (var o in orders)
            {
                var point = points.FirstOrDefault(p => p.Id == o.PUPId);
                string address = point != null ? point.FullAddress : "Адрес не найден";

                OrderCard card = new OrderCard();

                card.SetData(o, address);

                if (AuthInfo.Role == AuthInfo.UserRole.Administrator)
                {
                    card.Click += (s, e) => {
                        var editForm = new AddEditOrderForm(o);
                        if (editForm.ShowDialog() == DialogResult.OK) LoadOrders();
                    };
                }
                fLPanelOrders.Controls.Add(card);
            }
        }

        private void OrdersForm_Load(object sender, EventArgs e)
        {
            LoadOrders();
            labelUserFIO.Text = AuthInfo.UserName;
            if (AuthInfo.Role != AuthInfo.UserRole.Administrator) buttonCreateOrder.Visible = false;
        }

        private void OrdersForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isLogout || isSwitchToProducts) return;

            DialogResult dResult = MessageBox.Show("Выйти из приложения?", "Подтверждение выхода.", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dResult == DialogResult.No) e.Cancel = true;
            else
            {
                this.FormClosing -= OrdersForm_FormClosing;
                Application.Exit();
            }
        }

        private void buttonLogout_Click(object sender, EventArgs e)
        {
            isLogout = true;
            DialogResult dResult = MessageBox.Show("Выйти на экран авторизации?", "Подтверждение разлогина.", MessageBoxButtons.YesNo);
            if (dResult == DialogResult.Yes)
            {
                this.Close();
                _authForm.Show();
            }
            else isLogout = false;
        }

        private void buttonCreateOrder_Click(object sender, EventArgs e)
        {
            AddEditOrderForm addEditOrderForm = new AddEditOrderForm();
            addEditOrderForm.ShowDialog();

            if (addEditOrderForm.DialogResult == DialogResult.OK) LoadOrders();
        }

        private void buttonProducts_Click(object sender, EventArgs e)
        {
            isSwitchToProducts = true;
            _productsForm.isSwitchToOrders = false;
            _productsForm.Show();
            this.Close();
        }
    }
}
