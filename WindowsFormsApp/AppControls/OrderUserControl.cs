using MarvelBoots.AppConstants;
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
    public partial class OrderUserControl : UserControl
    {
        private Order _order;
        public OrderUserControl(Order order)
        {
            _order = order;
            InitializeComponent();
            ShowInfo();
            HighlightUnconfirmed();
            HighlightClosedPeriod();
        }

        private void HighlightClosedPeriod()
        {
            if (_order.IdOrder <= Constant.LastOrderInClosedPeriod)
            {
                BackColor = Color.LightGray;
            }
        }

        private void HighlightUnconfirmed()
        {
            if (_order.Status == Constant.Cart)
            {
                this.BackColor = ColorTranslator.FromHtml(Constant.LightRed);
            }
        }

        private void ShowInfo()
        {
            idLabel.Text = $"Id: {_order.IdOrder}";
            dateLabel.Text = $"Дата: {_order.Date}";
            clientLabel.Text = $"Клиент: {_order.User}";
            statusLabel.Text = $"Статус: {_order.Status}";
        }

        private void panel1_Click(object sender, EventArgs e)
        {
            if (UserSession.User.IsAdmin())
            {
                // STUD Подготовить возможность для администратора 
                // наполнять заказ для конкретного пользователя,
                // используя корзину.

                // Открыл заказ на просмотр - получил этого пользователя в сессию корзины.

                // Менеджеру это не требуется: 
                // он может наполнять товарными позициями заказ,
                // только который сам создал.                
                UserSession.CartUser = _order.User;
            }


            OrderListForm currentForm = (OrderListForm)this.Parent.Parent.Parent.Parent;

            OrderDetailForm whereTo = new OrderDetailForm();
            whereTo.EntityId = _order.IdOrder;


            FormManager.NavigateTo(whereTo, currentForm);
        }
    }
}
