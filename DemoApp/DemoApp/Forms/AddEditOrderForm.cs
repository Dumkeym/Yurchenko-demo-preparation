using System;
using System.Windows.Forms;
using DemoApp.Data;

namespace DemoApp.Forms
{
    public partial class AddEditOrderForm : Form
    {
        private bool _isEditMode;
        private readonly Order _editingOrder;
        private OrderRepository _repo = new OrderRepository();

        public AddEditOrderForm(Order order = null)
        {
            InitializeComponent();
            _isEditMode = order != null;
            _editingOrder = order;

            this.Text = _isEditMode ? "Редактирование заказа" : "Добавление заказа";
            labelUserFIO.Text = AuthInfo.UserName;
        }

        private void AddEditOrderForm_Load(object sender, EventArgs e)
        {
            LoadPUPs();
            LoadStatuses();

            if (_isEditMode)
            {
                textBoxArticle.Text = _editingOrder.Article;
                comboBoxStatus.Text = _editingOrder.Status;
                comboBoxPUP.SelectedValue = _editingOrder.PUPId;
                dTPickerOrderDate.Value = _editingOrder.OrderDate;
                dTPickerDeliveryDate.Value = _editingOrder.DeliveryDate;
            }
            else
            {
                comboBoxStatus.SelectedIndex = 0;
                dTPickerOrderDate.Value = DateTime.Now;
                dTPickerDeliveryDate.Value = DateTime.Now.AddDays(3);
            }

            buttonDelete.Visible = _isEditMode;
        }

        private void LoadPUPs()
        {
            comboBoxPUP.DataSource = _repo.GetPoints();
            comboBoxPUP.DisplayMember = "FullAddress";
            comboBoxPUP.ValueMember = "Id";
        }

        private void LoadStatuses()
        {
            comboBoxStatus.Items.Clear();
            var statuses = _repo.GetStatuses();
            if (statuses.Count == 0) statuses.AddRange(new[] { "Новый", "Завершен", "В пути" });
            comboBoxStatus.Items.AddRange(statuses.ToArray());
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (dTPickerOrderDate.Value > dTPickerDeliveryDate.Value)
                {
                    MessageBox.Show("Дата доставки не может быть раньше даты заказа!");
                    return;
                }

                var order = new Order
                {
                    Id = _isEditMode ? _editingOrder.Id : 0,
                    Article = textBoxArticle.Text.Trim(),
                    Status = comboBoxStatus.Text,
                    PUPId = (int)comboBoxPUP.SelectedValue,
                    OrderDate = dTPickerOrderDate.Value,
                    DeliveryDate = dTPickerDeliveryDate.Value,
                    UserSurname = AuthInfo.UserName.Split(' ')[0],
                    UserName = AuthInfo.UserName.Split(' ').Length > 1 ? AuthInfo.UserName.Split(' ')[1] : ""
                };

                if (_isEditMode) _repo.Update(order);
                else _repo.Add(order);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка сохранения: " + ex.Message); }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Удалить этот заказ?", "Внимание", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _repo.Delete(_editingOrder.Id);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void buttonBack_Click(object sender, EventArgs e) => this.Close();
    }
}