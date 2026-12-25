using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using WinFormsApp1;

namespace WinFormsApp2
{
    public partial class CreateTovarForm : Form
    {
        static string connectionString = DBHelper.connectionString;
        static string type = "Create";
        static string art = "";
        public CreateTovarForm(string inputType, string Art)
        {
            InitializeComponent();
            switch (inputType)
            {
                case "Edit":
                    this.Text = "Изменение товара";
                    lblText.Text = "Изменение товара";
                    type = "Edit";
                    btnCreate.Text = "Изменить";
                    break;
                default:
                    this.Text = "Создание товара";
                    type = "Create";
                    btnDelete.Hide();
                    break;
            }
            cbIzmer.Items.Clear();
            foreach (string pu in GetTypes.ProductUnits)
            {
                cbIzmer.Items.Add(pu);
            }
            cbIzmer.SelectedIndex = 0;
            cbSupp.Items.Clear();
            foreach (string ps in GetTypes.ProductSupplyers)
            {
                cbSupp.Items.Add(ps);
            }
            cbSupp.SelectedIndex = 0;
            cbManu.Items.Clear();
            foreach (string pm in GetTypes.ProductManufacturers)
            {
                cbManu.Items.Add(pm);
            }
            cbManu.SelectedIndex = 0;
            cbCat.Items.Clear();
            foreach (string pc in GetTypes.ProductCategory)
            {
                cbCat.Items.Add(pc);
            }
            cbCat.SelectedIndex = 0;
        }

        public void Create(string articule, string name, int value, decimal price, int supplyer, int manufacturer, int category, int discount, int units, string description, string photo)
        {
            string sqlQueryCreate = "INSERT INTO products (articule, name, fk_unit_type, price, fk_supplyer, fk_manufacturer, fk_category, discount, units, description, photo) VALUES (@Articule, @Name, @Value, @Price, @Supplyer, @Manufacturer, @Category, @Discount, @Units, @Description, @Photo);";
            string sqlQueryEdit = "UPDATE products SET name = @Name, fk_unit_type = @Value, price = @Price, fk_supplyer = @Supplyer, fk_manufacturer = @Manufacturer, fk_category = @Category, discount = @Discount, units = @Units, description = @Description, photo = @Photo WHERE articule = @Articule;";
            string sqlQueryDelete = "DELETE FROM products WHERE articule = @Articule;";

            string sqlQuery = "";
            if (type == "Create")
            {
                sqlQuery = sqlQueryCreate;
            }
            else if (type == "Delete")
            {
                sqlQuery = sqlQueryDelete;
            }
            else
            {
                sqlQuery = sqlQueryEdit;
            }
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(sqlQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Articule", articule);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Value", value);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Supplyer", supplyer);
                        cmd.Parameters.AddWithValue("@Manufacturer", manufacturer);
                        cmd.Parameters.AddWithValue("@Category", category);
                        cmd.Parameters.AddWithValue("@Discount", discount);
                        cmd.Parameters.AddWithValue("@Units", units);
                        cmd.Parameters.AddWithValue("@Description", description);
                        cmd.Parameters.AddWithValue("@Photo", photo);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected == 0 && type != "Create")
                        {
                            throw new Exception("Проверьте данные! База данных сообщила, что было затронуто 0 строк!");
                        }

                        if (type == "Delete")
                        {
                            MessageBox.Show($"Удаление произошло успешно!", "Успешно!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show($"Запись произошла успешно!", "Успешно!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string temp = "";
                switch (type)
                {
                    case "Edit":
                        temp = "изменения";
                        break;
                    case "Delete":
                        temp = "удаления";
                        break;
                    default:
                        temp = "добавления";
                        break;
                }
                MessageBox.Show($"{ex}", $"Ошибка {temp}!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void EditDataImport(string articule, string name, int value, decimal price, int supplyer, int manufacturer, int category, int discount, int units, string description, string photo)
        {
            lblText.Text = "Изменение товара " + articule;
            art = articule;
            tbArt.Text = articule;
            tbArt.ReadOnly = true;
            tbName.Text = name;
            cbIzmer.SelectedIndex = value - 1;
            tbPrice.Text = price.ToString();
            cbSupp.SelectedIndex = supplyer - 1;
            cbManu.SelectedIndex = manufacturer - 1;
            cbCat.SelectedIndex = category - 1;
            tbDisc.Text = discount.ToString();
            tbUnits.Text = units.ToString();
            tbDesc.Text = description;
            tbPhoto.Text = photo;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void CreateTovarForm_Load(object sender, EventArgs e)
        {

        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                string articule = tbArt.Text;
                string name = tbName.Text;
                int value = cbIzmer.SelectedIndex + 1;
                decimal price = decimal.Parse(tbPrice.Text);
                if (price <= 0 && type != "Delete")
                {
                    throw new Exception("Цена не может быть больше 0!");
                }
                int supplyer = cbSupp.SelectedIndex + 1;
                int manufacturer = cbManu.SelectedIndex + 1;
                int category = cbCat.SelectedIndex + 1;
                int units = int.Parse(tbUnits.Text);
                if (units < 0 && type != "Delete")
                {
                    throw new Exception("Количество товара не может быть меньше 0!");
                }
                int discount = int.Parse(tbDisc.Text);
                if (discount is < 0 or > 100 && type != "Delete")
                {
                    throw new Exception("Скидка дожна быть в пределах от 0 до 100!");
                }
                string photo = tbPhoto.Text;
                string description = tbDesc.Text;
                Create(articule, name, value, price, supplyer, manufacturer, category, discount, units, description, photo);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Проверьте введённые данные на валидность!\n{ex}", "Ошибка запроса!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void tbManu_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbPhoto_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы точно хотите удаить данный товар?", "Требуется подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                type = "Delete";
                btnCreate_Click(sender, e);
            }

        }
    }
}
