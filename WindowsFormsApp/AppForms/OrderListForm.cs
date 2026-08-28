using MarvelBoots.AppControls;
using MarvelBoots.AppModels;
using MarvelBoots.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp;

namespace MarvelBoots.AppForms
{
    public partial class OrderListForm : ParentForm
    {
        private List<Order> _orders;
        public OrderListForm()
        {
            InitializeComponent();
            SetTitle("Список заказов");
        }

        private void OrderListForm_Load(object sender, EventArgs e)
        {
            SelectOrders();
            ShowOrders();
        }

        private void ShowOrders()
        {
            foreach (Order order in _orders)
            {
                flowLayoutPanel1.Controls.Add(new OrderUserControl(order));
            }
        }

        private void SelectOrders()
        {
            _orders = Program.context.Order.OrderBy(o => o.Date).ToList();
        }

        private void newOrderButton_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo(new OrderCreateUpdateForm(), this);
        }
    }
}
