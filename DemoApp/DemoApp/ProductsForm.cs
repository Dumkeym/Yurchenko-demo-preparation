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
using DemoApp.Helpers;

namespace DemoApp
{
    public partial class ProductsForm : Form
    {
        Form authForm = new AuthForm();

        private bool isLogout = false;
        static string connectionString = @"Data Source=DESKTOP-DJ6F641;Initial Catalog=DemoDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        private List<Product> products = new List<Product>();
        private ProductRepository _repository = new ProductRepository();

        public ProductsForm(AuthForm authForm)
        {
            InitializeComponent();
            ShowTools();
            LoadProducts();

            labelUserFIO.Text = AuthInfo.UserName.ToString();
        }


        private void ShowTools() //показ элементов сортировки и поиска в зависимости от роли
        {
            bool allowed = AuthInfo.Role == AuthInfo.UserRole.Administrator || AuthInfo.Role == AuthInfo.UserRole.Manager;
            panelTools.Visible = allowed;
        }

        private void LoadProducts()
        {
            var products = _repository.GetAll();
            fLPanelProducts.Controls.Clear();

            foreach (var item in products)
            {
                ProductCard card = new ProductCard();
                card.SetData(item);
                fLPanelProducts.Controls.Add(card);
            }
        }

        private void buttonLogout_Click(object sender, EventArgs e)
        {
            isLogout = true;

            DialogResult dResult = MessageBox.Show("Вернуться на экран авторизации?", "Выход на начальный экран.", MessageBoxButtons.YesNo);
            if (dResult == DialogResult.Yes)
            {
                this.Close();
                authForm.Show();
            }
        }

        private void ProductsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isLogout) return;

            DialogResult dResult = MessageBox.Show("Закрыть приложение?", "Подтверждение выхода.", MessageBoxButtons.YesNo);
            if (dResult == DialogResult.No) e.Cancel = true;
            else
            {
                this.FormClosing -= ProductsForm_FormClosing;
                Application.Exit();
            }
        }
    }
}
