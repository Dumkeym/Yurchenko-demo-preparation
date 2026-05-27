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
using DemoApp.Forms;
using DemoApp.Helpers;

namespace DemoApp
{
    public partial class ProductsForm : Form
    {
        private bool isLogout = false;
        public bool isSwitchToOrders = false;
        private AuthForm _authForm;
        static string connectionString = @"Data Source=DESKTOP-DJ6F641;Initial Catalog=DemoDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        private List<Product> _products = new List<Product>();
        private ProductRepository _repository = new ProductRepository();

        public ProductsForm(AuthForm authForm)
        {
            InitializeComponent();
            _authForm = authForm;
            this.Load += ProductsForm_Load;
        }


        private void ShowTools() //показ элементов сортировки/поиска в зависимости от роли
        {
            bool allowed = AuthInfo.Role == AuthInfo.UserRole.Administrator || AuthInfo.Role == AuthInfo.UserRole.Manager;
            bool isAdmin = AuthInfo.Role == AuthInfo.UserRole.Administrator;
            panelTools.Visible = allowed;
            buttonAddProduct.Visible = isAdmin;
            comboBoxSuppliers.Visible = isAdmin;
            labelSupplier.Visible = isAdmin;
        }

        private void LoadProducts()
        {
            try
            {
                _products = _repository.GetAll();
                ApplySearchAndSort();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void RenderProducts(List<Product> prodList)
        {
            fLPanelProducts.SuspendLayout();
            fLPanelProducts.Controls.Clear();
            
            foreach (var item in prodList)
            {
                ProductCard prodCard = new ProductCard();
                prodCard.SetData(item);

                if (AuthInfo.Role == AuthInfo.UserRole.Administrator)
                    prodCard.Click += (s, e) => OpenEditForm(item);

                fLPanelProducts.Controls.Add(prodCard);
            }
            fLPanelProducts.ResumeLayout();
        }

        private bool Contains(string value, string token)
        {
            if (string.IsNullOrEmpty(value)) return false;
            return value.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private bool ContainsInAnyTextField(Product prod, string token)
        {
            return Contains(prod.Article, token) || Contains(prod.Name, token) || Contains(prod.Description, token) || Contains(prod.Manufacturer, token) ||
                Contains(prod.Supplier, token) || Contains(prod.Unit, token);
        }

        private void ApplySearchAndSort()
        {
            IEnumerable<Product> query = _products;

            //логика поиска
            string search = textBoxSearch.Text.Trim().ToLower();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var tokens = search.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                query = query.Where(p => tokens.All(t => ContainsInAnyTextField(p, t)));
            }

            //фильтрация по поставщику
            if (comboBoxSuppliers.SelectedIndex > 0)
            {
                //насколько понял по заданию, нужно сортировать именно по определённым поставщикам, либо по всем
                string selected = comboBoxSuppliers.SelectedItem.ToString();
                query = query.Where(p => p.Supplier == selected);

                /*string sortType = comboBoxSuppliers.SelectedItem.ToString();
                if (sortType.Contains("Поставщик А-Я")) query = query.OrderBy(p => p.Supplier);
                else if (sortType.Contains("Поставщик Я-А")) query = query.OrderByDescending(p => p.Supplier);*/
            }

            //сортировка по остатку на складе
            if (comboBoxStock.SelectedIndex > 0)
            {
                string sortType = comboBoxStock.SelectedItem.ToString();
                if (sortType.Contains("возрастанию")) query = query.OrderBy(p => p.Stock);
                else if (sortType.Contains("убыванию")) query = query.OrderByDescending(p => p.Stock);
            }

            //вывод сообщения, если при поиске ничего не найдено
            var resultList = query.ToList();

            if (resultList.Count == 0)
            {
                labelSearchNotFound.Visible = true;
                fLPanelProducts.Visible = false;
            }
            else
            {
                labelSearchNotFound.Visible = false;
                fLPanelProducts.Visible = true;
                RenderProducts(query.ToList());
            }
        }

        //заполнение comboBox поставщиков
        private void FillSuppliers()
        {
            var suppliers = _products.Select(p => p.Supplier)
                .Distinct().OrderBy(s => s).ToList();

            comboBoxSuppliers.Items.Clear();
            comboBoxSuppliers.Items.Add("Все поставщики");
            
            foreach( var supplier in suppliers)
            {
                comboBoxSuppliers.Items.Add(supplier);
            }
            comboBoxSuppliers.SelectedIndex = 0;
        }

        private void OpenEditForm(Product prod)
        {
            var form = new AddEditProductForm(prod);

            if (form.ShowDialog() == DialogResult.OK) LoadProducts();
        }

        //исправлена логика выхода, связанная с лишним объявлением экземпляра AuthForm
        private void buttonLogout_Click(object sender, EventArgs e)
        {
            isLogout = true;

            DialogResult dResult = MessageBox.Show("Вернуться на экран авторизации?", "Выход на начальный экран.", MessageBoxButtons.YesNo);
            if (dResult == DialogResult.Yes)
            {
                this.Close();
                _authForm.Show();
            }
            else isLogout = false;
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            ShowTools();
            LoadProducts();

            textBoxSearch.TextChanged += (s, ev) => ApplySearchAndSort();
            comboBoxStock.SelectedIndexChanged += (s, ev) => ApplySearchAndSort();
            comboBoxSuppliers.SelectedIndexChanged += (s, ev) => ApplySearchAndSort();

            ApplySearchAndSort();
            FillSuppliers();

            labelUserFIO.Text = AuthInfo.UserName.ToString();
        }

        private void ProductsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isLogout || isSwitchToOrders) return;

            DialogResult dResult = MessageBox.Show("Закрыть приложение?", "Подтверждение выхода.", MessageBoxButtons.YesNo);
            if (dResult == DialogResult.No) e.Cancel = true;
            else
            {
                this.FormClosing -= ProductsForm_FormClosing;
                Application.Exit();
            }
        }

        private void buttonAddProduct_Click(object sender, EventArgs e)
        {
            OpenEditForm(null);
        }

        private void buttonOrders_Click(object sender, EventArgs e)
        {
            isSwitchToOrders = true;
            isLogout = false;
            var ordersForm = new OrdersForm(_authForm, this);
            ordersForm.Show();
            this.Hide();
        }
    }
}
