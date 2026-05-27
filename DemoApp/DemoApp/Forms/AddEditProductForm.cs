using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DemoApp.Data;
using DemoApp.Helpers;

namespace DemoApp.Forms
{
    public partial class AddEditProductForm : Form
    {
        private readonly ProductRepository _repository = new ProductRepository();
        private readonly Product _editingProduct;
        private readonly bool _isEditMode;

        private string _imgFileName = "";
        private readonly string _imagesFolder = Path.Combine(Application.StartupPath, "ProductImages");

        public AddEditProductForm(Product product = null)
        {
            InitializeComponent();
            _editingProduct = product;
            _isEditMode = product != null;

            this.Text = _isEditMode ? "Редактирование товара" : "Добавление товара";
            labelUserFIO.Text = AuthInfo.UserName;
            buttonDelete.Visible = _isEditMode;

            if (!Directory.Exists(_imagesFolder)) Directory.CreateDirectory(_imagesFolder);

            comboBoxCategory.DropDownStyle = ComboBoxStyle.DropDown;
            comboBoxManufacturer.DropDownStyle = ComboBoxStyle.DropDown;

            LoadDictionaries();
            LoadProductData();
        }

        private void LoadProductData()
        {
            if (!_isEditMode) return;

            textBoxArticle.Text = _editingProduct.Article;
            textBoxName.Text = _editingProduct.Name;
            textBoxDescription.Text = _editingProduct.Description;
            textBoxSupplier.Text = _editingProduct.Supplier;
            comboBoxCategory.Text = _editingProduct.Category;
            comboBoxManufacturer.Text = _editingProduct.Manufacturer;
            numericUpDownDiscount.Value = _editingProduct.Discount;
            numericUpDownPrice.Value = _editingProduct.Price;
            numericUpDownStock.Value = _editingProduct.Stock;

            _imgFileName = _editingProduct.Photo;
            ShowImage(_imgFileName);
        }

        private void ShowImage(string fileName)
        {
            string fullPath = Path.Combine(_imagesFolder, fileName ?? "");

            if (!string.IsNullOrEmpty(fileName) && File.Exists(fullPath))
            {
                using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                {
                    pictureBoxPhoto.Image = Image.FromStream(stream);
                }
            }
            else
            {
                string stub = Path.Combine(_imagesFolder, "picture.png");
                if (File.Exists(stub)) pictureBoxPhoto.ImageLocation = stub;
                else pictureBoxPhoto.Image = null;
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(textBoxArticle.Text)) { MessageBox.Show("Введите артикул."); return false; }
            if (string.IsNullOrWhiteSpace(textBoxName.Text)) { MessageBox.Show("Введите название."); return false; }
            if (string.IsNullOrWhiteSpace(comboBoxCategory.Text)) { MessageBox.Show("Выберите категорию."); return false; }
            if (string.IsNullOrWhiteSpace(comboBoxManufacturer.Text)) { MessageBox.Show("Выберите производителя."); return false; }

            if (numericUpDownPrice.Value < 0) { MessageBox.Show("Цена не может быть < 0."); return false; }
            if (numericUpDownStock.Value < 0) { MessageBox.Show("Склад не может быть < 0."); return false; }

            return true;
        }

        //заполнение категорий и производителей
        private void LoadDictionaries()
        {
            try
            {
                comboBoxCategory.Items.Clear();
                var categories = _repository.GetUniqueCategories();
                comboBoxCategory.Items.AddRange(categories.ToArray());

                comboBoxManufacturer.Items.Clear();
                var manufacturers = _repository.GetUniqueManufacturers();
                comboBoxManufacturer.Items.AddRange(manufacturers.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки списков: " + ex.Message);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                var product = new Product
                {
                    Id = _isEditMode ? _editingProduct.Id : 0,
                    Article = textBoxArticle.Text.Trim(),
                    Name = textBoxName.Text.Trim(),
                    Description = textBoxDescription.Text.Trim(),
                    Supplier = textBoxSupplier.Text.Trim(),
                    Category = comboBoxCategory.Text.Trim(),
                    Manufacturer = comboBoxManufacturer.Text.Trim(),
                    Unit = _editingProduct?.Unit ?? "шт.",
                    Photo = _imgFileName,
                    Price = numericUpDownPrice.Value,
                    Stock = (int)numericUpDownStock.Value,
                    Discount = numericUpDownDiscount.Value
                };

                if (_isEditMode) _repository.Update(product);
                else _repository.Add(product);

                MessageBox.Show("Данные сохранены.");
                this.DialogResult = DialogResult.OK; 
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Удалить этот товар?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                _repository.Delete(_editingProduct.Id);
                
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void buttonAddPicture_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Images|*.png;*.jpg;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var tempImg = Image.FromFile(ofd.FileName))
                    {
                        if (tempImg.Width > 300 || tempImg.Height > 200)
                        {
                            MessageBox.Show("Размер фото не должен превышать 300x200 пикселей!");
                            return;
                        }
                    }

                    string newFileName = Path.GetFileName(ofd.FileName);
                    string destPath = Path.Combine(_imagesFolder, newFileName);

                    if (!string.IsNullOrEmpty(_imgFileName) && _imgFileName != newFileName)
                    {
                        string oldPath = Path.Combine(_imagesFolder, _imgFileName);

                        pictureBoxPhoto.Image?.Dispose();
                        pictureBoxPhoto.Image = null;
                        if (File.Exists(oldPath)) File.Delete(oldPath);
                    }

                    File.Copy(ofd.FileName, destPath, true);

                    _imgFileName = newFileName;
                    ShowImage(_imgFileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке фото: " + ex.Message);
                }
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}