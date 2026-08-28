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

namespace MarvelBoots.AppForms
{
    public partial class ParentForm : Form
    {
        public int EntityId { get; set; } = -1;
        public ParentForm()
        {
            InitializeComponent();
        }

        private void ParentForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        public void HideBackButton()
        {
            backButton.Visible = false;
        }

        public void SetTitle(string title)
        {
            this.Text = "\"Чудо Обувь\": " + title;
            this.titleLabel.Text = title;
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            FormManager.GoBack(this);
        }

        private void ParentForm_Load(object sender, EventArgs e)
        {
            ShowUser();
            ShowCartIcon();
        }

        private void ShowCartIcon()
        {
            cartPictureBox.Visible = OrderManager.CartExists();
        }

        private void ShowUser()
        {
            if (UserSession.User != null)
            {
                fullNameLabel.Text = $"{UserSession.User}";
                roleLabel.Text = UserSession.User.Role;
            }
        }

        private void cartPictureBox_Click(object sender, EventArgs e)
        {
            Order cart = OrderManager.GetCart();

            OrderDetailForm whereTo = new OrderDetailForm();
            whereTo.EntityId = cart.IdOrder;

            FormManager.NavigateTo(whereTo, this);
        }

        private void logoPictureBox_MouseHover(object sender, EventArgs e)
        {
            if (!(this.GetType() == typeof(LoginForm) || this.GetType() == typeof(ProductListForm)))
            {
                logoPictureBox.Cursor = Cursors.Hand;
            }
        }

        private void logoPictureBox_Click(object sender, EventArgs e)
        {
            if (!(this.GetType() == typeof(LoginForm) || this.GetType() == typeof(ProductListForm)))
            {
                FormManager.NavigateTo(new ProductListForm(), this);
            }
        }
    }
}
