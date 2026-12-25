namespace WinFormsApp1
{
    partial class plitka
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
            tableLayoutPanel1 = new TableLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            lblCategoryName = new Label();
            lblDescription = new Label();
            lblManufacturer = new Label();
            lblPrice = new Label();
            lblUnit = new Label();
            pbPhoto = new PictureBox();
            lblDiscount = new Label();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbPhoto).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30.32787F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 69.6721344F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 1, 0);
            tableLayoutPanel1.Controls.Add(pbPhoto, 0, 0);
            tableLayoutPanel1.Controls.Add(lblDiscount, 2, 0);
            tableLayoutPanel1.Location = new Point(3, 2);
            tableLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(758, 138);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel1.Controls.Add(lblCategoryName);
            flowLayoutPanel1.Controls.Add(lblDescription);
            flowLayoutPanel1.Controls.Add(lblManufacturer);
            flowLayoutPanel1.Controls.Add(lblPrice);
            flowLayoutPanel1.Controls.Add(lblUnit);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(189, 3);
            flowLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(418, 132);
            flowLayoutPanel1.TabIndex = 0;
            flowLayoutPanel1.WrapContents = false;
            // 
            // lblCategoryName
            // 
            lblCategoryName.AutoSize = true;
            lblCategoryName.Font = new Font("Arial", 12F);
            lblCategoryName.Location = new Point(3, 0);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(129, 18);
            lblCategoryName.TabIndex = 0;
            lblCategoryName.Text = "lblCategoryName";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Arial", 9F);
            lblDescription.Location = new Point(3, 18);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(83, 15);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "lblDescription";
            // 
            // lblManufacturer
            // 
            lblManufacturer.AutoSize = true;
            lblManufacturer.Font = new Font("Arial", 9F);
            lblManufacturer.Location = new Point(3, 33);
            lblManufacturer.Name = "lblManufacturer";
            lblManufacturer.Size = new Size(91, 15);
            lblManufacturer.TabIndex = 2;
            lblManufacturer.Text = "lblManufacturer";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Arial", 9F);
            lblPrice.Location = new Point(3, 48);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(48, 15);
            lblPrice.TabIndex = 4;
            lblPrice.Text = "lblPrice";
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Font = new Font("Arial", 7F);
            lblUnit.ForeColor = SystemColors.ControlDarkDark;
            lblUnit.Location = new Point(3, 63);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(38, 13);
            lblUnit.TabIndex = 6;
            lblUnit.Text = "lblUnit";
            // 
            // pbPhoto
            // 
            pbPhoto.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pbPhoto.BorderStyle = BorderStyle.FixedSingle;
            pbPhoto.Location = new Point(4, 3);
            pbPhoto.Margin = new Padding(3, 2, 3, 2);
            pbPhoto.Name = "pbPhoto";
            pbPhoto.Size = new Size(178, 132);
            pbPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            pbPhoto.TabIndex = 1;
            pbPhoto.TabStop = false;
            pbPhoto.Click += pbPhoto_Click;
            // 
            // lblDiscount
            // 
            lblDiscount.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblDiscount.AutoSize = true;
            lblDiscount.BorderStyle = BorderStyle.FixedSingle;
            lblDiscount.Font = new Font("Arial", 9F);
            lblDiscount.Location = new Point(614, 1);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(140, 136);
            lblDiscount.TabIndex = 2;
            lblDiscount.Text = "lblDiscount";
            lblDiscount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // plitka
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "plitka";
            Size = new Size(764, 145);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbPhoto).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label lblCategoryName;
        private Label lblDescription;
        private Label lblManufacturer;
        private Label lblPrice;
        private Label lblUnit;
        private PictureBox pbPhoto;
        private Label lblDiscount;
    }
}
