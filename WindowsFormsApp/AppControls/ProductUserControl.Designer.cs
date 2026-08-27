namespace MarvelBoots.AppControls
{
    partial class ProductUserControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.photoPictureBox = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.idLabel = new System.Windows.Forms.Label();
            this.priceLabel = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.compositionLabel = new System.Windows.Forms.Label();
            this.stockLabel = new System.Windows.Forms.Label();
            this.categoryLabel = new System.Windows.Forms.Label();
            this.manufacturerNameLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.photoPictureBox)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // photoPictureBox
            // 
            this.photoPictureBox.Location = new System.Drawing.Point(20, 20);
            this.photoPictureBox.Name = "photoPictureBox";
            this.photoPictureBox.Size = new System.Drawing.Size(100, 100);
            this.photoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.photoPictureBox.TabIndex = 0;
            this.photoPictureBox.TabStop = false;
            this.photoPictureBox.Click += new System.EventHandler(this.ProductUserControl_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.idLabel);
            this.panel1.Controls.Add(this.priceLabel);
            this.panel1.Location = new System.Drawing.Point(617, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(100, 100);
            this.panel1.TabIndex = 1;
            this.panel1.Click += new System.EventHandler(this.ProductUserControl_Click);
            // 
            // idLabel
            // 
            this.idLabel.AutoSize = true;
            this.idLabel.Location = new System.Drawing.Point(65, 87);
            this.idLabel.Name = "idLabel";
            this.idLabel.Size = new System.Drawing.Size(35, 13);
            this.idLabel.TabIndex = 3;
            this.idLabel.Text = "label1";
            this.idLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.idLabel.Click += new System.EventHandler(this.ProductUserControl_Click);
            // 
            // priceLabel
            // 
            this.priceLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.priceLabel.Location = new System.Drawing.Point(0, 0);
            this.priceLabel.Name = "priceLabel";
            this.priceLabel.Size = new System.Drawing.Size(100, 40);
            this.priceLabel.TabIndex = 1;
            this.priceLabel.Text = "label1";
            this.priceLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.priceLabel.Click += new System.EventHandler(this.ProductUserControl_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.compositionLabel);
            this.panel2.Controls.Add(this.stockLabel);
            this.panel2.Controls.Add(this.categoryLabel);
            this.panel2.Controls.Add(this.manufacturerNameLabel);
            this.panel2.Location = new System.Drawing.Point(138, 20);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(460, 100);
            this.panel2.TabIndex = 2;
            this.panel2.Click += new System.EventHandler(this.ProductUserControl_Click);
            // 
            // compositionLabel
            // 
            this.compositionLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.compositionLabel.Location = new System.Drawing.Point(0, 53);
            this.compositionLabel.Name = "compositionLabel";
            this.compositionLabel.Size = new System.Drawing.Size(460, 47);
            this.compositionLabel.TabIndex = 3;
            this.compositionLabel.Text = "label1";
            this.compositionLabel.Click += new System.EventHandler(this.ProductUserControl_Click);
            // 
            // stockLabel
            // 
            this.stockLabel.AutoSize = true;
            this.stockLabel.Location = new System.Drawing.Point(0, 40);
            this.stockLabel.Name = "stockLabel";
            this.stockLabel.Size = new System.Drawing.Size(35, 13);
            this.stockLabel.TabIndex = 2;
            this.stockLabel.Text = "label1";
            this.stockLabel.Click += new System.EventHandler(this.ProductUserControl_Click);
            // 
            // categoryLabel
            // 
            this.categoryLabel.AutoSize = true;
            this.categoryLabel.Location = new System.Drawing.Point(0, 27);
            this.categoryLabel.Name = "categoryLabel";
            this.categoryLabel.Size = new System.Drawing.Size(35, 13);
            this.categoryLabel.TabIndex = 1;
            this.categoryLabel.Text = "label1";
            this.categoryLabel.Click += new System.EventHandler(this.ProductUserControl_Click);
            // 
            // manufacturerNameLabel
            // 
            this.manufacturerNameLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.manufacturerNameLabel.Location = new System.Drawing.Point(0, 0);
            this.manufacturerNameLabel.Name = "manufacturerNameLabel";
            this.manufacturerNameLabel.Size = new System.Drawing.Size(460, 23);
            this.manufacturerNameLabel.TabIndex = 0;
            this.manufacturerNameLabel.Text = "label1";
            this.manufacturerNameLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.manufacturerNameLabel.Click += new System.EventHandler(this.ProductUserControl_Click);
            // 
            // ProductUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.photoPictureBox);
            this.Margin = new System.Windows.Forms.Padding(20, 0, 20, 20);
            this.Name = "ProductUserControl";
            this.Size = new System.Drawing.Size(738, 138);
            this.Click += new System.EventHandler(this.ProductUserControl_Click);
            ((System.ComponentModel.ISupportInitialize)(this.photoPictureBox)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox photoPictureBox;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label manufacturerNameLabel;
        private System.Windows.Forms.Label categoryLabel;
        private System.Windows.Forms.Label stockLabel;
        private System.Windows.Forms.Label compositionLabel;
        private System.Windows.Forms.Label priceLabel;
        private System.Windows.Forms.Label idLabel;
    }
}
