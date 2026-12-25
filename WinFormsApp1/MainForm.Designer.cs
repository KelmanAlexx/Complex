namespace WinFormsApp1
{
    partial class MainForm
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
            pictureBox1 = new PictureBox();
            lblName = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnManager = new Button();
            btnAdmin = new Button();
            cbSort = new ComboBox();
            btnBack = new Button();
            txtSearch = new TextBox();
            lblRole = new Label();
            lblSearch = new Label();
            lblSortirovka = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(12, 4);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(170, 37);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // lblName
            // 
            lblName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblName.AutoSize = true;
            lblName.Font = new Font("Arial", 9F);
            lblName.Location = new Point(601, 7);
            lblName.Name = "lblName";
            lblName.Size = new Size(54, 15);
            lblName.TabIndex = 2;
            lblName.Text = "lblName";
            lblName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(7, 84);
            flowLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(788, 450);
            flowLayoutPanel1.TabIndex = 3;
            flowLayoutPanel1.WrapContents = false;
            // 
            // btnManager
            // 
            btnManager.Font = new Font("Arial", 9F);
            btnManager.Location = new Point(100, 50);
            btnManager.Margin = new Padding(3, 2, 3, 2);
            btnManager.Name = "btnManager";
            btnManager.Size = new Size(82, 22);
            btnManager.TabIndex = 4;
            btnManager.Text = "Заказы";
            btnManager.UseVisualStyleBackColor = true;
            btnManager.Click += btnManager_Click_1;
            // 
            // btnAdmin
            // 
            btnAdmin.Font = new Font("Arial", 9F);
            btnAdmin.Location = new Point(12, 50);
            btnAdmin.Margin = new Padding(3, 2, 3, 2);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(82, 22);
            btnAdmin.TabIndex = 5;
            btnAdmin.Text = "Добавить";
            btnAdmin.UseVisualStyleBackColor = true;
            btnAdmin.Click += btnAdmin_Click;
            // 
            // cbSort
            // 
            cbSort.Font = new Font("Arial", 9F);
            cbSort.FormattingEnabled = true;
            cbSort.Location = new Point(657, 47);
            cbSort.Margin = new Padding(3, 2, 3, 2);
            cbSort.Name = "cbSort";
            cbSort.Size = new Size(100, 23);
            cbSort.TabIndex = 6;
            cbSort.Text = "id";
            cbSort.SelectedIndexChanged += cbSort_SelectedIndexChanged;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(763, 47);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(32, 23);
            btnBack.TabIndex = 7;
            btnBack.Text = "🔎";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Arial", 9F);
            txtSearch.Location = new Point(461, 49);
            txtSearch.Margin = new Padding(3, 2, 3, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(110, 21);
            txtSearch.TabIndex = 8;
            // 
            // lblRole
            // 
            lblRole.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Arial", 9F);
            lblRole.Location = new Point(601, 26);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(46, 15);
            lblRole.TabIndex = 9;
            lblRole.Text = "lblRole";
            lblRole.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Arial", 9F);
            lblSearch.Location = new Point(410, 52);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(45, 15);
            lblSearch.TabIndex = 10;
            lblSearch.Text = "Поиск:";
            // 
            // lblSortirovka
            // 
            lblSortirovka.AutoSize = true;
            lblSortirovka.Font = new Font("Arial", 9F);
            lblSortirovka.Location = new Point(577, 52);
            lblSortirovka.Name = "lblSortirovka";
            lblSortirovka.Size = new Size(78, 15);
            lblSortirovka.TabIndex = 11;
            lblSortirovka.Text = "Сортировка:";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(807, 543);
            Controls.Add(lblSortirovka);
            Controls.Add(lblSearch);
            Controls.Add(lblRole);
            Controls.Add(txtSearch);
            Controls.Add(btnBack);
            Controls.Add(cbSort);
            Controls.Add(btnAdmin);
            Controls.Add(btnManager);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(lblName);
            Controls.Add(pictureBox1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            Text = "MainForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblWelcome;
        private Label lblName;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnManager;
        private Button btnAdmin;
        private ComboBox cbSort;
        private Button btnBack;
        private TextBox txtSearch;
        private Label lblRole;
        private Label lblSearch;
        private Label lblSortirovka;
    }
}