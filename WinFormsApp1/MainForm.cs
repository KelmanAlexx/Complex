using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using WinFormsApp2;

namespace WinFormsApp1
{
    public partial class MainForm : Form
    {
        public static string rol;
        public MainForm(string name, string role)
        {
            InitializeComponent();
            rol = role;
            pictureBox1.Image = Image.FromFile("C:\\Users\\student\\Desktop\\icons\\logo.png");
            this.BackColor = ColorTranslator.FromHtml("#87CEFA");
            if (role == "Администратор")
            {
                this.Text = $"Добро пожаловать, {name}!";
                lblName.Text = name;
                lblRole.Text = role;
            }
            else if (role == "Менеджер")
            {
                this.Text = $"Добро пожаловать, {name}!";
                lblName.Text = name;
                lblRole.Text = role;
                btnAdmin.Hide();
            }
            else if (role == "Авторизированный клиент")
            {
                this.Text = $"Добро пожаловать, {name}!";
                lblName.Text = name;
                lblRole.Text = role;
                btnAdmin.Hide();
                btnManager.Hide();
                lblSearch.Hide();
                txtSearch.Hide();
                lblSortirovka.Text = "Фильтр:";
            }
            else
            {
                this.Text = $"Добро пожаловать, Гость!";
                lblRole.Text = "Гость";
                btnAdmin.Hide();
                btnManager.Hide();
                lblName.Hide();
                cbSort.Hide();
                txtSearch.Hide();
                btnBack.Hide();
                lblSearch.Hide();
                lblSortirovka.Hide();
            }
            flowLayoutPanel1.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            cbSort.Items.Clear();
            GetTypes.Initial();
            if (rol != "Авторизированный клиент")
            {
                foreach (SortTypes st in Enum.GetValues(typeof(SortTypes)))
                {
                    if (st == SortTypes.earticule)
                    {
                        continue;
                    }
                    if (st == SortTypes.efilter) 
                    {
                        continue;
                    }
                    cbSort.Items.Add(st);
                }
            }
            else
            {
                foreach (string st in GetTypes.ProductCategory)
                {
                    cbSort.Items.Add(st);
                }
            }
            cbSort.SelectedIndex = 0;
            Main();
        }

        public void Main()
        {
            try
            {
                string search = txtSearch.Text;
                SortTypes st = SortTypes.id;
                if (rol == "Авторизированный клиент")
                {
                    st = SortTypes.efilter;
                    int temp = cbSort.SelectedIndex + 1;
                    search = temp.ToString();
                }
                else
                {
                    st = (SortTypes)cbSort.SelectedItem;
                }
                string[][] main = DBHelper.Start(st, search);
                if (main.Length == 0) {
                    MessageBox.Show("По вашему запросу не найдено ни одного товара!", "Внимание!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                flowLayoutPanel1.Controls.Clear();
                foreach (string[] s in main)
                {
                    if (int.Parse(s[3]) <= 0 || int.Parse(s[7]) < 0 || int.Parse(s[7]) > 100)
                    {
                        if (rol == "Администратор")
                        {
                            MessageBox.Show($"Товар {s[1]} с артикулем {s[0]} имеет не валидную цену или скидку и не будет отображён пользователям!\nИсправьте ошибку в данных полях как можно скорее!", "Ошибка товара!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            continue;
                        }
                    }
                    plitka pl = new plitka(rol);
                    pl.ImportData(s);
                    flowLayoutPanel1.Controls.Add(pl);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка получения данных! \nПроверьте связь с базой данных!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show($"{ex}", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void cbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*
            if (cbSort.SelectedIndex == 0)
            {
                SortTypes st = SortTypes.id;
                Main(st);
            }
            else if (cbSort.SelectedIndex == 1)
            {
                SortTypes st = SortTypes.name;
                Main(st);
            }
            else if (cbSort.SelectedIndex == 2)
            {
                SortTypes st = SortTypes.price;
                Main(st);
            }
            else if (cbSort.SelectedIndex == 3)
            {
                SortTypes st = SortTypes.discount;
                Main(st);
            }
            else
            {
                MessageBox.Show("Не верный запрос!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            */
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnManager_Click(object sender, EventArgs e)
        {
            OrdersForm of = new OrdersForm(rol);
            of.Owner = this;
            if (of.ShowDialog() == DialogResult.OK)
            {
                Main();
            }
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            CreateTovarForm ctv = new CreateTovarForm("Create", "");
            ctv.Owner = this;
            if (ctv.ShowDialog() == DialogResult.OK)
            {
                Main();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Main();
        }

        private void btnManager_Click_1(object sender, EventArgs e)
        {
            OrdersForm of = new OrdersForm(rol);
            of.Owner = this;
            if (of.ShowDialog() == DialogResult.OK)
            {
                Main();
            }
        }
    }
}
