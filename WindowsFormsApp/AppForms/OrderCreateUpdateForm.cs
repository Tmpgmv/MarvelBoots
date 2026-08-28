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
    public partial class OrderCreateUpdateForm : ParentForm
    {
        private Order _order;
        public OrderCreateUpdateForm()
        {
            InitializeComponent();
        }

        public void SetTitle()
        {
            bool isNew = EntityId < 0;

            if (isNew)
            {
                SetTitle($"Новый заказ");
            }
            else
            {
                SetTitle($"Изменить заказ {EntityId}");
            }
        }

        private void OrderCreateUpdateForm_Load(object sender, EventArgs e)
        {
            SetTitle();
            FillClientDataSource();
            HandleNewOrExistingOrder();
        }

        private void HandleNewOrExistingOrder()
        {
            bool isNew = EntityId < 0;

            if (isNew)
            {
                HideFieldsInNewOrder();
            }
            else
            {
                HideClientComboBox();
                LoadData();
                ShowData();
            }
        }

        private void HideClientComboBox()
        {
            label1.Visible = false;
            clientComboBox.Visible = false;
        }

        private void ShowData()
        {
            dateTimePicker.Value = _order.Date;
            statusComboBox.SelectedItem = _order.Status;
        }

        private void LoadData()
        {
            _order = Program.context.Order.Find(EntityId);
        }

        private void HideFieldsInNewOrder()
        {
            label2.Visible = false;
            dateTimePicker.Visible = false;
            statusComboBox.Visible = false;
            label3.Visible = false;
        }

        private void FillClientDataSource()
        {
            clientComboBox.DataSource = Program.context.User.Where(u => u.Role == "Авторизованный пользователь").OrderBy(u => u.LastName).ToList();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            bool isNew = EntityId < 0;

            if (isNew)
            {
                User user = (User)clientComboBox.SelectedItem;
                
                if (OrderManager.CartExists(user))
                {
                    if (UserSession.User.IsAdmin())
                    {
                        UserSession.CartUser = user;
                    }

                    MessageBox.Show($"У пользователя {user} уже есть заказ в статусе \"Корзина\".",
                                    $"У пользователя {user} уже есть заказ в статусе \"Корзина\".",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
                else
                {
                    // STUD Корзины у пользователя нет - сохранить пользователя корзины в сессию.
                    // И создать корзину.
                    UserSession.CartUser = user;
                    OrderManager.CreateCart(user);

                    // Сообщение пользователю.
                    MessageBox.Show($"Создана корзина для пользователя {user}.",
                                    $"Создана корзина для пользователя {user}.",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
                // Переадресация. 
                FormManager.NavigateTo(new ProductListForm(), this);
            }
            else
            {
                // STUD Если заказ не новый - изменить дату и/или статус.
                // Клиента не меняем.
                DateTime newDate = dateTimePicker.Value;
                string newStatus = (string)statusComboBox.SelectedItem;

                OrderManager.UpdateOrder(_order, newDate, newStatus);

                //  Перейти в карточку заказа.
                OrderDetailForm whereTo = new OrderDetailForm();
                whereTo.EntityId = EntityId;
                FormManager.NavigateTo(whereTo, this);
            }
        }
    }
}
