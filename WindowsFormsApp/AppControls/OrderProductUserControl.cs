using MarvelBoots.AppForms;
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

namespace MarvelBoots.AppControls
{
    public partial class OrderProductUserControl : UserControl
    {
        private OrderProduct _orderProduct;
        public OrderProductUserControl(OrderProduct orderProduct)
        {
            _orderProduct = orderProduct;
            InitializeComponent();
            ShowInfo();
            ShowDeleteButton();
        }

        private void ShowDeleteButton()
        {
            deleteButton.Visible = OrderManager.CanEditAndConfirmCart(_orderProduct.Order);
        }

        private void ShowInfo()
        {
            manufacturerNameLabel.Text = $"{_orderProduct.Product.Manufacturer.ManufacturerName} | {_orderProduct.Product.ProductName}";
            sizeLabel.Text = $"Размер: {_orderProduct.Size}";
            stockLabel.Text = $"Количество: {_orderProduct.Amount} шт.";
            totalLabel.Text = $"Сумма:\n {_orderProduct.Amount * _orderProduct.OrderProductPrice} руб.";
            priceLabel.Text = $"Цена: {_orderProduct.OrderProductPrice} руб.";
            idLabel.Text = $"Id: {_orderProduct.Product.IdProduct}";
            photoPictureBox.Image = _orderProduct.Product.GetImage();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            // STUD Удалить товарную позицию.
            OrderManager.DeleteOrderProduct(_orderProduct);

            // STUD Перейти на форму заказа.
            OrderDetailForm currentForm = (OrderDetailForm)this.Parent.Parent.Parent.Parent;
            OrderDetailForm whereTo = new OrderDetailForm();
            whereTo.EntityId = currentForm.EntityId;
            FormManager.NavigateTo(whereTo, currentForm, false);
        }
    }
}
