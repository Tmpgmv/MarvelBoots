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
            }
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
