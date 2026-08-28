using MarvelBoots.AppControls;
using MarvelBoots.AppModels;
using MarvelBoots.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp;

namespace MarvelBoots.AppForms
{
    public partial class ProductListForm : ParentForm
    {
        private List<Product> _products;
        public ProductListForm()
        {
            InitializeComponent();
            SetTitle("Каталог товаров");
            ShowOrdersButton();
        }

        private void ShowOrdersButton()
        {
            ordersButton.Visible = UserSession.User.IsAdmin() || UserSession.User.IsManager();
        }

        private void ProductListForm_Load(object sender, EventArgs e)
        {
            RefreshList();            
        }

        private void RefreshList()
        {
            ClearProducts();
            SelectProducts();
            ShowProducts();
        }

        private void ClearProducts()
        {
            flowLayoutPanel1.Controls.Clear();
        }

        private void ShowProducts()
        {
            foreach (Product product in _products)
            {
                flowLayoutPanel1.Controls.Add(new ProductUserControl(product));
            }
        }

        private void SelectProducts()
        {

            string searchInput = searchTextBox.Text.Trim();
            bool cheapFirstInput = cheapFirst.Checked;
            string categoryInput = (string)categoryComboBox.SelectedItem;

            IQueryable<Product> tmpProducts = Program.context.ProductSize.Where(p => p.Stock > 0).
                Select(p => p.Product).Distinct();


            if (!String.IsNullOrEmpty(searchInput))
            {
                tmpProducts = tmpProducts.Where(obj => DbFunctions.Like(obj.ProductName, "%" + searchInput + "%")
                || DbFunctions.Like(obj.Description, "%" + searchInput + "%")
                );
            }

            if (categoryInput != null && categoryInput != "Все категории")
            {
                tmpProducts = tmpProducts.Where(p => p.Category == categoryInput);
            }

            _products = tmpProducts.ToList();

            // STUD Cортируем с учетом скидки.
            _products = cheapFirstInput
                ? _products.OrderBy(p => p.GetPrice()).ToList()
                : _products.OrderByDescending(p => p.GetPrice()).ToList();
        }

        private void cheapFirst_CheckedChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void expensiveFirst_CheckedChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void categoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void searchTextBox_TextChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void ordersButton_Click(object sender, EventArgs e)
        {
            FormManager.NavigateTo(new OrderListForm(), this);
        }
    }
}
