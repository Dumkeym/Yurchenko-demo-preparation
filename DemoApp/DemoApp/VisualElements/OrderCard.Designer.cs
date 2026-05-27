namespace DemoApp.VisualElements
{
    partial class OrderCard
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.labelArticleValue = new System.Windows.Forms.Label();
            this.labelStateValue = new System.Windows.Forms.Label();
            this.labelAddressValue = new System.Windows.Forms.Label();
            this.labelOrderDateValue = new System.Windows.Forms.Label();
            this.panelDeliveryDate = new System.Windows.Forms.Panel();
            this.labelDeliveryDateValue = new System.Windows.Forms.Label();
            this.panelWrapper = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1.SuspendLayout();
            this.panelDeliveryDate.SuspendLayout();
            this.panelWrapper.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 96.92308F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 3.076923F));
            this.tableLayoutPanel1.Controls.Add(this.labelArticleValue, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelStateValue, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.labelAddressValue, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelOrderDateValue, 0, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 47.91667F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52.08333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(260, 128);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // labelArticleValue
            // 
            this.labelArticleValue.AutoSize = true;
            this.labelArticleValue.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelArticleValue.Location = new System.Drawing.Point(3, 0);
            this.labelArticleValue.Name = "labelArticleValue";
            this.labelArticleValue.Size = new System.Drawing.Size(82, 15);
            this.labelArticleValue.TabIndex = 2;
            this.labelArticleValue.Text = "ART002934F";
            // 
            // labelStateValue
            // 
            this.labelStateValue.AutoSize = true;
            this.labelStateValue.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelStateValue.Location = new System.Drawing.Point(3, 32);
            this.labelStateValue.Name = "labelStateValue";
            this.labelStateValue.Size = new System.Drawing.Size(81, 15);
            this.labelStateValue.TabIndex = 3;
            this.labelStateValue.Text = "Доставляется";
            // 
            // labelAddressValue
            // 
            this.labelAddressValue.AutoSize = true;
            this.labelAddressValue.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelAddressValue.Location = new System.Drawing.Point(3, 67);
            this.labelAddressValue.Name = "labelAddressValue";
            this.labelAddressValue.Size = new System.Drawing.Size(191, 15);
            this.labelAddressValue.TabIndex = 5;
            this.labelAddressValue.Text = "42151, г. Лесной, ул. Подгорная, 8";
            // 
            // labelOrderDateValue
            // 
            this.labelOrderDateValue.AutoSize = true;
            this.labelOrderDateValue.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelOrderDateValue.Location = new System.Drawing.Point(3, 102);
            this.labelOrderDateValue.Name = "labelOrderDateValue";
            this.labelOrderDateValue.Size = new System.Drawing.Size(61, 15);
            this.labelOrderDateValue.TabIndex = 7;
            this.labelOrderDateValue.Text = "17.04.2026";
            // 
            // panelDeliveryDate
            // 
            this.panelDeliveryDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDeliveryDate.Controls.Add(this.labelDeliveryDateValue);
            this.panelDeliveryDate.Location = new System.Drawing.Point(273, 3);
            this.panelDeliveryDate.Name = "panelDeliveryDate";
            this.panelDeliveryDate.Size = new System.Drawing.Size(109, 134);
            this.panelDeliveryDate.TabIndex = 1;
            // 
            // labelDeliveryDateValue
            // 
            this.labelDeliveryDateValue.AutoSize = true;
            this.labelDeliveryDateValue.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDeliveryDateValue.Location = new System.Drawing.Point(21, 59);
            this.labelDeliveryDateValue.Name = "labelDeliveryDateValue";
            this.labelDeliveryDateValue.Size = new System.Drawing.Size(61, 15);
            this.labelDeliveryDateValue.TabIndex = 8;
            this.labelDeliveryDateValue.Text = "17.04.2026";
            // 
            // panelWrapper
            // 
            this.panelWrapper.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelWrapper.Controls.Add(this.tableLayoutPanel1);
            this.panelWrapper.Location = new System.Drawing.Point(3, 3);
            this.panelWrapper.Name = "panelWrapper";
            this.panelWrapper.Size = new System.Drawing.Size(266, 134);
            this.panelWrapper.TabIndex = 2;
            // 
            // OrderCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelWrapper);
            this.Controls.Add(this.panelDeliveryDate);
            this.Name = "OrderCard";
            this.Size = new System.Drawing.Size(385, 140);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.panelDeliveryDate.ResumeLayout(false);
            this.panelDeliveryDate.PerformLayout();
            this.panelWrapper.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panelDeliveryDate;
        private System.Windows.Forms.Panel panelWrapper;
        private System.Windows.Forms.Label labelOrderDateValue;
        private System.Windows.Forms.Label labelAddressValue;
        private System.Windows.Forms.Label labelStateValue;
        private System.Windows.Forms.Label labelArticleValue;
        private System.Windows.Forms.Label labelDeliveryDateValue;
    }
}
