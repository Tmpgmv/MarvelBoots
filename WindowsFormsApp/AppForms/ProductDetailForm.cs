using MarvelBoots.AppModels;
using MarvelBoots.Services;
using MarvelBoots.Validators;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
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
            ShowToCartControls();
        }

        private void ShowToCartControls()
        {
            bool visibility = UserSession.User.IsClient() || OrderManager.CartExists();
            amountLabel.Visible = visibility;
            toCartButton.Visible = visibility;
            amountNumericUpDown.Visible = visibility;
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

        private void toCartButton_Click(object sender, EventArgs e)
        {
            // STUD С формы получить данные (товар, размер, количество).
            double size = ((ProductSize)sizeComboBox.SelectedItem).Size;
            int amount = (int)amountNumericUpDown.Value;

            // STUD Получить корзину (заказ в статусе корзина).
            Order cart = OrderManager.GetOrCreateCart();


            try
            {
                // STUD Валидация(вдруг нехватка товара данного размера)
                StockValidator.NonNegative(_product.IdProduct, size, amount);

                // STUD Добавить товары к заказу.
                OrderManager.CreateOrUpdateOrderProduct(_product,
                                    size,
                                    amount);

            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, ex.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // STUD Сообщить пользователю.
            MessageBox.Show("Товар добавлен в корзину",
                "Товар добавлен в корзину",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // STUD Переадресовать в каталог.
            FormManager.NavigateTo(new ProductListForm(), this);
        }
    }
}
