namespace WinFormsApp2
{
    partial class CreateTovarForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCreate = new Button();
            tbArt = new TextBox();
            tbPrice = new TextBox();
            tbDisc = new TextBox();
            tbUnits = new TextBox();
            tbPhoto = new TextBox();
            tbDesc = new TextBox();
            lblText = new Label();
            lblArt = new Label();
            lblName = new Label();
            lblIzmer = new Label();
            lblPrice = new Label();
            lblSupp = new Label();
            lblManu = new Label();
            lblCat = new Label();
            lblDisc = new Label();
            lblUnit = new Label();
            lblPhoto = new Label();
            lblDesc = new Label();
            cbIzmer = new ComboBox();
            cbCat = new ComboBox();
            cbManu = new ComboBox();
            cbSupp = new ComboBox();
            tbName = new TextBox();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(161, 434);
            btnCreate.Margin = new Padding(3, 2, 3, 2);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(115, 22);
            btnCreate.TabIndex = 0;
            btnCreate.Text = "Создать";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // tbArt
            // 
            tbArt.Location = new Point(69, 77);
            tbArt.Margin = new Padding(3, 2, 3, 2);
            tbArt.Name = "tbArt";
            tbArt.PlaceholderText = "B302M1";
            tbArt.Size = new Size(110, 21);
            tbArt.TabIndex = 1;
            // 
            // tbPrice
            // 
            tbPrice.Location = new Point(69, 280);
            tbPrice.Margin = new Padding(3, 2, 3, 2);
            tbPrice.Name = "tbPrice";
            tbPrice.PlaceholderText = "1920";
            tbPrice.Size = new Size(110, 21);
            tbPrice.TabIndex = 4;
            // 
            // tbDisc
            // 
            tbDisc.Location = new Point(254, 218);
            tbDisc.Margin = new Padding(3, 2, 3, 2);
            tbDisc.Name = "tbDisc";
            tbDisc.PlaceholderText = "10";
            tbDisc.Size = new Size(110, 21);
            tbDisc.TabIndex = 8;
            // 
            // tbUnits
            // 
            tbUnits.Location = new Point(255, 280);
            tbUnits.Margin = new Padding(3, 2, 3, 2);
            tbUnits.Name = "tbUnits";
            tbUnits.PlaceholderText = "100";
            tbUnits.Size = new Size(110, 21);
            tbUnits.TabIndex = 9;
            // 
            // tbPhoto
            // 
            tbPhoto.Location = new Point(254, 343);
            tbPhoto.Margin = new Padding(3, 2, 3, 2);
            tbPhoto.Name = "tbPhoto";
            tbPhoto.PlaceholderText = "Photo.png";
            tbPhoto.Size = new Size(110, 21);
            tbPhoto.TabIndex = 10;
            tbPhoto.TextChanged += tbPhoto_TextChanged;
            // 
            // tbDesc
            // 
            tbDesc.Location = new Point(70, 398);
            tbDesc.Margin = new Padding(3, 2, 3, 2);
            tbDesc.Name = "tbDesc";
            tbDesc.PlaceholderText = "Позволяет поднять машину на 15 см ...";
            tbDesc.Size = new Size(294, 21);
            tbDesc.TabIndex = 11;
            // 
            // lblText
            // 
            lblText.AutoSize = true;
            lblText.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblText.Location = new Point(140, 22);
            lblText.Name = "lblText";
            lblText.Size = new Size(146, 15);
            lblText.TabIndex = 12;
            lblText.Text = "Создание нового товара";
            // 
            // lblArt
            // 
            lblArt.AutoSize = true;
            lblArt.Font = new Font("Arial", 9F);
            lblArt.Location = new Point(97, 60);
            lblArt.Name = "lblArt";
            lblArt.Size = new Size(51, 15);
            lblArt.TabIndex = 13;
            lblArt.Text = "Артикул";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Arial", 9F);
            lblName.Location = new Point(91, 130);
            lblName.Name = "lblName";
            lblName.Size = new Size(63, 15);
            lblName.TabIndex = 14;
            lblName.Text = "Название";
            lblName.Click += label2_Click;
            // 
            // lblIzmer
            // 
            lblIzmer.AutoSize = true;
            lblIzmer.Font = new Font("Arial", 9F);
            lblIzmer.Location = new Point(79, 200);
            lblIzmer.Name = "lblIzmer";
            lblIzmer.Size = new Size(89, 15);
            lblIzmer.TabIndex = 15;
            lblIzmer.Text = "Ед.измерения";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Arial", 9F);
            lblPrice.Location = new Point(102, 263);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(37, 15);
            lblPrice.TabIndex = 16;
            lblPrice.Text = "Цена";
            // 
            // lblSupp
            // 
            lblSupp.AutoSize = true;
            lblSupp.Font = new Font("Arial", 9F);
            lblSupp.Location = new Point(88, 326);
            lblSupp.Name = "lblSupp";
            lblSupp.Size = new Size(69, 15);
            lblSupp.TabIndex = 17;
            lblSupp.Text = "Поставщик";
            // 
            // lblManu
            // 
            lblManu.AutoSize = true;
            lblManu.Font = new Font("Arial", 9F);
            lblManu.Location = new Point(258, 60);
            lblManu.Name = "lblManu";
            lblManu.Size = new Size(96, 15);
            lblManu.TabIndex = 18;
            lblManu.Text = "Производитель";
            // 
            // lblCat
            // 
            lblCat.AutoSize = true;
            lblCat.Font = new Font("Arial", 9F);
            lblCat.Location = new Point(274, 130);
            lblCat.Name = "lblCat";
            lblCat.Size = new Size(65, 15);
            lblCat.TabIndex = 19;
            lblCat.Text = "Категория";
            // 
            // lblDisc
            // 
            lblDisc.AutoSize = true;
            lblDisc.Font = new Font("Arial", 9F);
            lblDisc.Location = new Point(283, 200);
            lblDisc.Name = "lblDisc";
            lblDisc.Size = new Size(49, 15);
            lblDisc.TabIndex = 20;
            lblDisc.Text = "Скидка";
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Font = new Font("Arial", 9F);
            lblUnit.Location = new Point(276, 263);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(66, 15);
            lblUnit.TabIndex = 21;
            lblUnit.Text = "На складе";
            // 
            // lblPhoto
            // 
            lblPhoto.AutoSize = true;
            lblPhoto.Font = new Font("Arial", 9F);
            lblPhoto.Location = new Point(271, 326);
            lblPhoto.Name = "lblPhoto";
            lblPhoto.Size = new Size(77, 15);
            lblPhoto.TabIndex = 22;
            lblPhoto.Text = "Файл с фото";
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.Font = new Font("Arial", 9F);
            lblDesc.Location = new Point(165, 380);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(106, 15);
            lblDesc.TabIndex = 23;
            lblDesc.Text = "Описание товара";
            // 
            // cbIzmer
            // 
            cbIzmer.FormattingEnabled = true;
            cbIzmer.Location = new Point(70, 218);
            cbIzmer.Margin = new Padding(3, 2, 3, 2);
            cbIzmer.Name = "cbIzmer";
            cbIzmer.Size = new Size(109, 23);
            cbIzmer.TabIndex = 24;
            // 
            // cbCat
            // 
            cbCat.FormattingEnabled = true;
            cbCat.Location = new Point(254, 148);
            cbCat.Margin = new Padding(3, 2, 3, 2);
            cbCat.Name = "cbCat";
            cbCat.Size = new Size(109, 23);
            cbCat.TabIndex = 26;
            // 
            // cbManu
            // 
            cbManu.FormattingEnabled = true;
            cbManu.Location = new Point(251, 77);
            cbManu.Margin = new Padding(3, 2, 3, 2);
            cbManu.Name = "cbManu";
            cbManu.Size = new Size(109, 23);
            cbManu.TabIndex = 27;
            // 
            // cbSupp
            // 
            cbSupp.FormattingEnabled = true;
            cbSupp.Location = new Point(70, 343);
            cbSupp.Margin = new Padding(3, 2, 3, 2);
            cbSupp.Name = "cbSupp";
            cbSupp.Size = new Size(109, 23);
            cbSupp.TabIndex = 28;
            // 
            // tbName
            // 
            tbName.Font = new Font("Arial", 9F);
            tbName.Location = new Point(70, 147);
            tbName.Margin = new Padding(3, 2, 3, 2);
            tbName.Name = "tbName";
            tbName.PlaceholderText = "Дамкрат";
            tbName.Size = new Size(110, 21);
            tbName.TabIndex = 29;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(305, 434);
            btnDelete.Margin = new Padding(3, 2, 3, 2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(60, 22);
            btnDelete.TabIndex = 30;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // CreateTovarForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(440, 478);
            Controls.Add(btnDelete);
            Controls.Add(tbName);
            Controls.Add(cbSupp);
            Controls.Add(cbManu);
            Controls.Add(cbCat);
            Controls.Add(cbIzmer);
            Controls.Add(lblDesc);
            Controls.Add(lblPhoto);
            Controls.Add(lblUnit);
            Controls.Add(lblDisc);
            Controls.Add(lblCat);
            Controls.Add(lblManu);
            Controls.Add(lblSupp);
            Controls.Add(lblPrice);
            Controls.Add(lblIzmer);
            Controls.Add(lblName);
            Controls.Add(lblArt);
            Controls.Add(lblText);
            Controls.Add(tbDesc);
            Controls.Add(tbPhoto);
            Controls.Add(tbUnits);
            Controls.Add(tbDisc);
            Controls.Add(tbPrice);
            Controls.Add(tbArt);
            Controls.Add(btnCreate);
            Font = new Font("Arial", 9F);
            Margin = new Padding(3, 2, 3, 2);
            Name = "CreateTovarForm";
            Text = "CreateTovarForm";
            Load += CreateTovarForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCreate;
        private TextBox tbArt;
        private TextBox tbPrice;
        private TextBox tbDisc;
        private TextBox tbUnits;
        private TextBox tbPhoto;
        private TextBox tbDesc;
        private Label lblText;
        private Label lblArt;
        private Label lblName;
        private Label lblIzmer;
        private Label lblPrice;
        private Label lblSupp;
        private Label lblManu;
        private Label lblCat;
        private Label lblDisc;
        private Label lblUnit;
        private Label lblPhoto;
        private Label lblDesc;
        private ComboBox cbIzmer;
        private ComboBox cbCat;
        private ComboBox cbManu;
        private ComboBox cbSupp;
        private TextBox tbName;
        private Button btnDelete;
    }
}