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
    public partial class ProductDetailForm : ParentForm
    {
        private Product _product;
        public ProductDetailForm()
        {
            InitializeComponent();
            SetTitle("Карточка товара");
        }

        private void ProductDetailForm_Load(object sender, EventArgs e)
        {
            SelectData();
            ShowInfo();
            FillSizeComboBox();
        }

        private void FillSizeComboBox()
        {
            List<ProductSize> sizes = Program.context.ProductSize
                .Where(p => p.ProductId == _product.IdProduct && p.Stock > 0)
                .OrderBy(p => p.Size)
                .ToList();

            sizeComboBox.DataSource = sizes;
        }

        private void ShowInfo()
        {
            manufacturerNameLabel.Text = $"Производитель: {_product.Manufacturer.ManufacturerName}";
            productNameLabel.Text = $"Наименование: {_product.ProductName}";
            categoryLabel.Text = $"Категория: {_product.Category}";
            subсategoryLabel.Text = $"Подкатегория: {_product.Subcategory}";
            stockLabel.Text = $"Количество: {_product.GetStock()}";
            compositionLabel.Text = $"Состав: {_product.Сomposition}";
            priceLabel.Text = $"Цена:\n {_product.GetPrice()} руб.";
            idLabel.Text = $"Id: {_product.IdProduct}";
            photoPictureBox.Image = _product.GetImage();
            descriptionLabel.Text = $"Описание: {_product.Description}";
            sizeRangeLabel.Text = $"Размерный ряд: {_product.GetSizeRange()}";
        }

        private void SelectData()
        {
            _product = Program.context.Product.Find(EntityId);
        }
    }
}
