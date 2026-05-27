namespace DemoApp
{
    partial class ProductCard
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBoxPhoto = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanelProducts = new System.Windows.Forms.TableLayoutPanel();
            this.labelAmountValue = new System.Windows.Forms.Label();
            this.labelAmount = new System.Windows.Forms.Label();
            this.labelUnitValue = new System.Windows.Forms.Label();
            this.labelUnit = new System.Windows.Forms.Label();
            this.labelPrice = new System.Windows.Forms.Label();
            this.labelSupplierValue = new System.Windows.Forms.Label();
            this.labelSupplier = new System.Windows.Forms.Label();
            this.labelManufacturerValue = new System.Windows.Forms.Label();
            this.labelManufacturer = new System.Windows.Forms.Label();
            this.labelDescriptionValue = new System.Windows.Forms.Label();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelNameValue = new System.Windows.Forms.Label();
            this.labelCategoryValue = new System.Windows.Forms.Label();
            this.fLPanelInner = new System.Windows.Forms.FlowLayoutPanel();
            this.labelPriceValueNoDiscount = new System.Windows.Forms.Label();
            this.labelPriceValueDiscount = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.labelDiscountValue = new System.Windows.Forms.Label();
            this.labelPanelDiscount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPhoto)).BeginInit();
            this.tableLayoutPanelProducts.SuspendLayout();
            this.fLPanelInner.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBoxPhoto
            // 
            this.pictureBoxPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxPhoto.Location = new System.Drawing.Point(3, 3);
            this.pictureBoxPhoto.Name = "pictureBoxPhoto";
            this.pictureBoxPhoto.Size = new System.Drawing.Size(160, 182);
            this.pictureBoxPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPhoto.TabIndex = 0;
            this.pictureBoxPhoto.TabStop = false;
            // 
            // tableLayoutPanelProducts
            // 
            this.tableLayoutPanelProducts.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Outset;
            this.tableLayoutPanelProducts.ColumnCount = 2;
            this.tableLayoutPanelProducts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelProducts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelProducts.Controls.Add(this.labelAmountValue, 1, 6);
            this.tableLayoutPanelProducts.Controls.Add(this.labelAmount, 0, 6);
            this.tableLayoutPanelProducts.Controls.Add(this.labelUnitValue, 1, 5);
            this.tableLayoutPanelProducts.Controls.Add(this.labelUnit, 0, 5);
            this.tableLayoutPanelProducts.Controls.Add(this.labelPrice, 0, 4);
            this.tableLayoutPanelProducts.Controls.Add(this.labelSupplierValue, 1, 3);
            this.tableLayoutPanelProducts.Controls.Add(this.labelSupplier, 0, 3);
            this.tableLayoutPanelProducts.Controls.Add(this.labelManufacturerValue, 1, 2);
            this.tableLayoutPanelProducts.Controls.Add(this.labelManufacturer, 0, 2);
            this.tableLayoutPanelProducts.Controls.Add(this.labelDescriptionValue, 1, 1);
            this.tableLayoutPanelProducts.Controls.Add(this.labelDescription, 0, 1);
            this.tableLayoutPanelProducts.Controls.Add(this.labelNameValue, 1, 0);
            this.tableLayoutPanelProducts.Controls.Add(this.labelCategoryValue, 0, 0);
            this.tableLayoutPanelProducts.Controls.Add(this.fLPanelInner, 2, 4);
            this.tableLayoutPanelProducts.Location = new System.Drawing.Point(166, 3);
            this.tableLayoutPanelProducts.Name = "tableLayoutPanelProducts";
            this.tableLayoutPanelProducts.RowCount = 7;
            this.tableLayoutPanelProducts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 56.14035F));
            this.tableLayoutPanelProducts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 43.85965F));
            this.tableLayoutPanelProducts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanelProducts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tableLayoutPanelProducts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tableLayoutPanelProducts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanelProducts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanelProducts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanelProducts.Size = new System.Drawing.Size(470, 182);
            this.tableLayoutPanelProducts.TabIndex = 1;
            // 
            // labelAmountValue
            // 
            this.labelAmountValue.AutoSize = true;
            this.labelAmountValue.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelAmountValue.Location = new System.Drawing.Point(239, 153);
            this.labelAmountValue.Name = "labelAmountValue";
            this.labelAmountValue.Size = new System.Drawing.Size(146, 17);
            this.labelAmountValue.TabIndex = 13;
            this.labelAmountValue.Text = "Количество на складе";
            // 
            // labelAmount
            // 
            this.labelAmount.AutoSize = true;
            this.labelAmount.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelAmount.Location = new System.Drawing.Point(5, 153);
            this.labelAmount.Name = "labelAmount";
            this.labelAmount.Size = new System.Drawing.Size(149, 17);
            this.labelAmount.TabIndex = 12;
            this.labelAmount.Text = "Количество на складе:";
            // 
            // labelUnitValue
            // 
            this.labelUnitValue.AutoSize = true;
            this.labelUnitValue.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelUnitValue.Location = new System.Drawing.Point(239, 125);
            this.labelUnitValue.Name = "labelUnitValue";
            this.labelUnitValue.Size = new System.Drawing.Size(129, 17);
            this.labelUnitValue.TabIndex = 11;
            this.labelUnitValue.Text = "Единица измерения";
            // 
            // labelUnit
            // 
            this.labelUnit.AutoSize = true;
            this.labelUnit.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelUnit.Location = new System.Drawing.Point(5, 125);
            this.labelUnit.Name = "labelUnit";
            this.labelUnit.Size = new System.Drawing.Size(132, 17);
            this.labelUnit.TabIndex = 10;
            this.labelUnit.Text = "Единица измерения:";
            // 
            // labelPrice
            // 
            this.labelPrice.AutoSize = true;
            this.labelPrice.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPrice.Location = new System.Drawing.Point(5, 100);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(43, 17);
            this.labelPrice.TabIndex = 8;
            this.labelPrice.Text = "Цена:";
            // 
            // labelSupplierValue
            // 
            this.labelSupplierValue.AutoSize = true;
            this.labelSupplierValue.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelSupplierValue.Location = new System.Drawing.Point(239, 74);
            this.labelSupplierValue.Name = "labelSupplierValue";
            this.labelSupplierValue.Size = new System.Drawing.Size(79, 17);
            this.labelSupplierValue.TabIndex = 7;
            this.labelSupplierValue.Text = "Поставщик";
            // 
            // labelSupplier
            // 
            this.labelSupplier.AutoSize = true;
            this.labelSupplier.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelSupplier.Location = new System.Drawing.Point(5, 74);
            this.labelSupplier.Name = "labelSupplier";
            this.labelSupplier.Size = new System.Drawing.Size(82, 17);
            this.labelSupplier.TabIndex = 6;
            this.labelSupplier.Text = "Поставщик:";
            // 
            // labelManufacturerValue
            // 
            this.labelManufacturerValue.AutoSize = true;
            this.labelManufacturerValue.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelManufacturerValue.Location = new System.Drawing.Point(239, 47);
            this.labelManufacturerValue.Name = "labelManufacturerValue";
            this.labelManufacturerValue.Size = new System.Drawing.Size(103, 17);
            this.labelManufacturerValue.TabIndex = 5;
            this.labelManufacturerValue.Text = "Производитель";
            // 
            // labelManufacturer
            // 
            this.labelManufacturer.AutoSize = true;
            this.labelManufacturer.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelManufacturer.Location = new System.Drawing.Point(5, 47);
            this.labelManufacturer.Name = "labelManufacturer";
            this.labelManufacturer.Size = new System.Drawing.Size(106, 17);
            this.labelManufacturer.TabIndex = 4;
            this.labelManufacturer.Text = "Производитель:";
            // 
            // labelDescriptionValue
            // 
            this.labelDescriptionValue.AutoSize = true;
            this.labelDescriptionValue.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDescriptionValue.Location = new System.Drawing.Point(239, 27);
            this.labelDescriptionValue.Name = "labelDescriptionValue";
            this.labelDescriptionValue.Size = new System.Drawing.Size(68, 17);
            this.labelDescriptionValue.TabIndex = 3;
            this.labelDescriptionValue.Text = "Описание";
            // 
            // labelDescription
            // 
            this.labelDescription.AutoSize = true;
            this.labelDescription.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDescription.Location = new System.Drawing.Point(5, 27);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(117, 17);
            this.labelDescription.TabIndex = 2;
            this.labelDescription.Text = "Описание товара:";
            // 
            // labelNameValue
            // 
            this.labelNameValue.AutoSize = true;
            this.labelNameValue.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelNameValue.Location = new System.Drawing.Point(239, 2);
            this.labelNameValue.Name = "labelNameValue";
            this.labelNameValue.Size = new System.Drawing.Size(170, 19);
            this.labelNameValue.TabIndex = 1;
            this.labelNameValue.Text = "Наименование товара";
            // 
            // labelCategoryValue
            // 
            this.labelCategoryValue.AutoSize = true;
            this.labelCategoryValue.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCategoryValue.Location = new System.Drawing.Point(5, 2);
            this.labelCategoryValue.Name = "labelCategoryValue";
            this.labelCategoryValue.Size = new System.Drawing.Size(139, 19);
            this.labelCategoryValue.TabIndex = 0;
            this.labelCategoryValue.Text = "Категория товара";
            // 
            // fLPanelInner
            // 
            this.fLPanelInner.Controls.Add(this.labelPriceValueNoDiscount);
            this.fLPanelInner.Controls.Add(this.labelPriceValueDiscount);
            this.fLPanelInner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fLPanelInner.Location = new System.Drawing.Point(239, 103);
            this.fLPanelInner.Name = "fLPanelInner";
            this.fLPanelInner.Size = new System.Drawing.Size(226, 17);
            this.fLPanelInner.TabIndex = 14;
            // 
            // labelPriceValueNoDiscount
            // 
            this.labelPriceValueNoDiscount.AutoSize = true;
            this.labelPriceValueNoDiscount.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPriceValueNoDiscount.Location = new System.Drawing.Point(3, 0);
            this.labelPriceValueNoDiscount.Name = "labelPriceValueNoDiscount";
            this.labelPriceValueNoDiscount.Size = new System.Drawing.Size(40, 17);
            this.labelPriceValueNoDiscount.TabIndex = 9;
            this.labelPriceValueNoDiscount.Text = "Цена";
            // 
            // labelPriceValueDiscount
            // 
            this.labelPriceValueDiscount.AutoSize = true;
            this.labelPriceValueDiscount.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPriceValueDiscount.Location = new System.Drawing.Point(49, 0);
            this.labelPriceValueDiscount.Name = "labelPriceValueDiscount";
            this.labelPriceValueDiscount.Size = new System.Drawing.Size(53, 17);
            this.labelPriceValueDiscount.TabIndex = 10;
            this.labelPriceValueDiscount.Text = "NoDisc";
            // 
            // panelRight
            // 
            this.panelRight.BackColor = System.Drawing.Color.White;
            this.panelRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelRight.Controls.Add(this.labelDiscountValue);
            this.panelRight.Controls.Add(this.labelPanelDiscount);
            this.panelRight.Location = new System.Drawing.Point(640, 3);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(133, 182);
            this.panelRight.TabIndex = 2;
            // 
            // labelDiscountValue
            // 
            this.labelDiscountValue.AutoSize = true;
            this.labelDiscountValue.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDiscountValue.Location = new System.Drawing.Point(45, 81);
            this.labelDiscountValue.Name = "labelDiscountValue";
            this.labelDiscountValue.Size = new System.Drawing.Size(53, 17);
            this.labelDiscountValue.TabIndex = 1;
            this.labelDiscountValue.Text = "00.00%";
            this.labelDiscountValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelPanelDiscount
            // 
            this.labelPanelDiscount.AutoSize = true;
            this.labelPanelDiscount.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPanelDiscount.Location = new System.Drawing.Point(2, 2);
            this.labelPanelDiscount.Name = "labelPanelDiscount";
            this.labelPanelDiscount.Size = new System.Drawing.Size(125, 15);
            this.labelPanelDiscount.TabIndex = 0;
            this.labelPanelDiscount.Text = "Действующая скидка";
            this.labelPanelDiscount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ProductCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.tableLayoutPanelProducts);
            this.Controls.Add(this.pictureBoxPhoto);
            this.Name = "ProductCard";
            this.Size = new System.Drawing.Size(775, 185);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPhoto)).EndInit();
            this.tableLayoutPanelProducts.ResumeLayout(false);
            this.tableLayoutPanelProducts.PerformLayout();
            this.fLPanelInner.ResumeLayout(false);
            this.fLPanelInner.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxPhoto;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelProducts;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label labelCategoryValue;
        private System.Windows.Forms.Label labelAmountValue;
        private System.Windows.Forms.Label labelAmount;
        private System.Windows.Forms.Label labelUnitValue;
        private System.Windows.Forms.Label labelUnit;
        private System.Windows.Forms.Label labelPriceValueNoDiscount;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.Label labelSupplierValue;
        private System.Windows.Forms.Label labelSupplier;
        private System.Windows.Forms.Label labelManufacturerValue;
        private System.Windows.Forms.Label labelManufacturer;
        private System.Windows.Forms.Label labelDescriptionValue;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.Label labelNameValue;
        private System.Windows.Forms.Label labelPanelDiscount;
        private System.Windows.Forms.Label labelDiscountValue;
        private System.Windows.Forms.FlowLayoutPanel fLPanelInner;
        private System.Windows.Forms.Label labelPriceValueDiscount;
    }
}
