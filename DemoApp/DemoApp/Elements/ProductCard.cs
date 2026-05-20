using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DemoApp.Helpers;
using DemoApp.Properties;

namespace DemoApp
{
    public partial class ProductCard : UserControl
    {
        public ProductCard()
        {
            InitializeComponent();
            labelPriceValueDiscount.Visible = false;
            ApplyClickToAll(this);
        }

        string emptyImgPath = Application.StartupPath + "\\ProductImages\\" + "picture.png";

        public int ProductId { get; set; }

        public void SetData(Product product)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));

            ProductId = product.Id;
            labelCategoryValue.Text = product.Category;
            labelNameValue.Text = product.Name;
            labelDescriptionValue.Text = product.Description;
            labelManufacturerValue.Text = product.Manufacturer;
            labelSupplierValue.Text = product.Supplier;
            labelUnitValue.Text = product.Unit;
            labelAmountValue.Text = Convert.ToString(product.Stock);
            labelDiscountValue.Text = $"{product.Discount}%";

            //логика расчёта и оформления скидки
            if (product.Discount > 0)
            {
                decimal discountAmount = product.Price / 100 * (decimal)product.Discount;
                string newPrice = (product.Price - discountAmount).ToString("F2");


                labelPriceValueNoDiscount.ForeColor = Color.Red;
                labelPriceValueNoDiscount.Font = new Font(labelPriceValueDiscount.Font, FontStyle.Strikeout);
                labelPriceValueNoDiscount.Text = Convert.ToString(product.Price);

                labelPriceValueDiscount.Visible = true;
                labelPriceValueDiscount.Text = newPrice;
            }

            //логика отображения фото в карточке
            if (string.IsNullOrWhiteSpace(product.Photo)) pictureBoxPhoto.ImageLocation = emptyImgPath;
            else
            {
                string imagePath = Application.StartupPath + "\\ProductImages\\" + product.Photo;
                if (System.IO.File.Exists(imagePath)) pictureBoxPhoto.ImageLocation = imagePath;
                else pictureBoxPhoto.ImageLocation = emptyImgPath;
            }

            //логика цветов в карточке -- исправлена логика перекраски
            this.BackColor = Color.White;
            panelRight.BackColor = Color.White;
            if (product.Discount > 15) panelRight.BackColor = Color.SeaGreen;
            if (product.Stock <= 0) this.BackColor = Color.SkyBlue;
        }

        //вся карточка продукта кликабельна, чтобы было проще перейти к её редактированию
        private void ApplyClickToAll(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                control.Click += (s, e) => this.OnClick(e);

                if (control.HasChildren) ApplyClickToAll(control);
            }
        }
    }
}
