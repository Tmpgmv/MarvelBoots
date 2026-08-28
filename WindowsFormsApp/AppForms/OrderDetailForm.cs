using MarvelBoots.AppConstants;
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
    public partial class OrderDetailForm : ParentForm
    {
        private Order _order;
        public OrderDetailForm()
        {
            InitializeComponent();
        }

        private void OrderDetailForm_Load(object sender, EventArgs e)
        {
            SelectData();
            ShowInfo();
            ShowConfirmIcon();
            SetTitle($"Заказ {EntityId}");
            ShowDeleteIcon();
            ShowOrderProduct();
            HighlightClosedPeriod();
            ShowEditIcon();
        }

        private void ShowEditIcon()
        {
            editPictureBox.Visible = OrderManager.CanEdit(_order);
        }

        private void HighlightClosedPeriod()
        {
            if (_order.IdOrder <= Constant.LastOrderInClosedPeriod)
            {
                BackColor = Color.LightGray;
            }
        }
        private void ShowOrderProduct()
        {
            foreach (OrderProduct op in _order.OrderProduct)
            {
                flowLayoutPanel1.Controls.Add(new OrderProductUserControl(op));
            }
        }

        private void ShowDeleteIcon()
        {
            deletePictureBox.Visible = OrderManager.CanDelete(_order);
        }

        private void ShowConfirmIcon()
        {
            confirmPictureBox.Visible = OrderManager.CanEditAndConfirmCart(_order);
        }

        private void ShowInfo()
        {
            clientLabel.Text = $"Клиент: {_order.User}";
            dateLabel.Text = $"Дата: {_order.Date}";
            statusLabel.Text = $"Статус: {_order.Status}";
            grandTotalLabel.Text = $"Итого по заказу:\n{_order.GrandTotal()} руб.";
        }

        private void SelectData()
        {
            _order = Program.context.Order.Find(EntityId);
        }

        private void deletePictureBox_Click(object sender, EventArgs e)
        {
            // STUD Удалить заказ.
            OrderManager.DeleteOrder(_order);
            // STUD Пересчитать итоги.
            ProductManager.RecalculateStock();

            // STUD Переадресация без сохранения истории.
            FormManager.NavigateTo(new ProductListForm(), this, false);
        }

        private void confirmPictureBox_Click(object sender, EventArgs e)
        {
            // STUD Подтвердить заказ.
            OrderManager.UpdateOrder(_order, DateTime.Now, Constant.Confirmed);

            // STUD Пересчитать итоги.
            ProductManager.RecalculateStock();

            // STUD Переадресация.
            FormManager.NavigateTo(new ProductListForm(), this);
        }

        private void editPictureBox_Click(object sender, EventArgs e)
        {
            OrderCreateUpdateForm whereTo = new OrderCreateUpdateForm();
            whereTo.EntityId = _order.IdOrder;

            FormManager.NavigateTo(whereTo, this);
        }
    }
}
