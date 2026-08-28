using MarvelBoots.AppModels;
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
    }
}
