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
        }

        private void SelectData()
        {
            _product = Program.context.Product.Find(EntityId);
        }
    }
}
