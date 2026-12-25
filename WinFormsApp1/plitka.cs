using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp2;

namespace WinFormsApp1
{
    public partial class plitka : UserControl
    {
        public static string art = "";
        public plitka(string rol)
        {
            InitializeComponent();
            if (rol == "Администратор")
            {
                MakeClickable(this, Tile_Click);
            }
        }

        private string articule, name, izmerenie, supplyer, manufacturer, category, description, photo;
        private int price, discount, unit;

        public void ImportData(string[] input)
        {
            articule = input[0];
            name = input[1];
            izmerenie = GetTypes.Search("uni", int.Parse(input[2]));
            price = int.Parse(input[3]);
            supplyer = GetTypes.Search("sup", int.Parse(input[4]));
            manufacturer = GetTypes.Search("man", int.Parse(input[5]));
            category = GetTypes.Search("cat", int.Parse(input[6]));
            discount = int.Parse(input[7]);
            unit = int.Parse(input[8]);
            description = input[9];
            photo = input[10];

            art = articule;
            lblCategoryName.Text = $"{category} | {name}";
            lblDescription.Text = $"Описание: {description}";
            lblManufacturer.Text = $"Производитель: {manufacturer}";
            if (discount == 0)
            {
                lblPrice.Text = $"Цена: {price}";
            }
            else
            {
                lblPrice.Text = $"Цена: {price} -> {price - price * discount / 100}";
                lblPrice.Font = new Font(lblPrice.Font, FontStyle.Strikeout);
                lblPrice.ForeColor = ColorTranslator.FromHtml("#4A148C");
            }
            lblUnit.Text = $"Cкидка:{discount}%";
            if (unit > 5)
            {
                lblDiscount.Text = $"Количество на складе:\n{unit} {izmerenie} - много";
            }
            else
            {
                lblDiscount.Text = $"Количество на складе:\n{unit} {izmerenie} - мало";
            }
            if (unit < 3)
            {
                tableLayoutPanel1.BackColor = ColorTranslator.FromHtml("#FFC9C9");
            }
            if (discount < 0 || discount > 100 || price <= 0)
            {
                tableLayoutPanel1.BackColor = Color.LightCoral;
                lblUnit.Text = $"Осталось на складе: {unit} -> 0";
                lblUnit.Font = new Font(lblPrice.Font, FontStyle.Strikeout);
            }
            lblCategoryName.ForeColor = ColorTranslator.FromHtml("#4A148C");
            try
            {
                pbPhoto.Image = Image.FromFile($"C:\\Users\\student\\Desktop\\icons\\{photo}");
            }
            catch (Exception ex)
            {
                pbPhoto.Image = Image.FromFile("C:\\Users\\student\\Desktop\\icons\\picture.png");
            }
        }

        private void MakeClickable(Control control, EventHandler clickHandler)
        {
            control.Cursor = Cursors.Hand;
            control.Click += clickHandler;

            foreach (Control child in control.Controls)
            {
                MakeClickable(child, clickHandler);
            }
        }

        
        private void Tile_Click(object sender, EventArgs e)
        {
            string[][] main = DBHelper.Start(SortTypes.earticule, articule);
            if (main.Length == 1)
            {
                foreach (string[] s in main)
                {
                    CreateTovarForm ctf = new CreateTovarForm("Edit", art);
                    ctf.EditDataImport(s[0], s[1], int.Parse(s[2]), decimal.Parse(s[3]), int.Parse(s[4]), int.Parse(s[5]), int.Parse(s[6]), int.Parse(s[7]), int.Parse(s[8]), s[9], s[10]);
                    ctf.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show($"Найдено {main.Length} столюцов с таким артикулем! Исправьте артикуль!", "Ошибка редактирования!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pbPhoto_Click(object sender, EventArgs e)
        {
            
        }
    }
}
