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

namespace DemoApp.VisualElements
{
    public partial class OrderCard : UserControl
    {
        public OrderCard()
        {
            InitializeComponent();
            ApplyClickToAll(this);
        }

        public void SetData(Order order, string fullAddress)
        {
            labelArticleValue.Text = order.Article;
            labelStateValue.Text = order.Status;
            labelAddressValue.Text = fullAddress;
            labelOrderDateValue.Text = order.OrderDate.ToShortDateString();
            labelDeliveryDateValue.Text = order.DeliveryDate.ToShortDateString();
        }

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
