using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace WinFormsApp1
{
    public enum SortTypes
    {
        id = 0,
        name = 1,
        price = 2,
        discount = 3,
        articule = 4,
        earticule = 5,
        efilter = 6
    }
    public static class SortTypeHelper
    {
        public static string GetCommand(SortTypes inputType, string inputSearch)
        {
            switch (inputType)
            {
                case SortTypes.id:
                    return $"SELECT * FROM products WHERE name ILIKE '%{inputSearch}%';";
                case SortTypes.name:
                    return $"SELECT * FROM products WHERE name ILIKE '%{inputSearch}%' ORDER BY name;";
                case SortTypes.price:
                    return $"SELECT * FROM products WHERE name ILIKE '%{inputSearch}%' ORDER BY price - price * (discount / 100);";
                case SortTypes.discount:
                    return $"SELECT * FROM products WHERE name ILIKE '%{inputSearch}%' ORDER BY discount DESC;";
                case SortTypes.articule:
                    return $"SELECT * FROM products WHERE articule ILIKE '%{inputSearch}%' ORDER BY articule DESC;";
                case SortTypes.earticule:
                    return $"SELECT * FROM products WHERE articule ILIKE '{inputSearch}' ORDER BY articule DESC;";
                case SortTypes.efilter:
                    int inp = int.Parse(inputSearch);
                    return $"SELECT * FROM products WHERE fk_category = {inputSearch} ORDER BY price - price * (discount / 100);";
                default:
                    MessageBox.Show("Не верный параметр сортировки! \nПараметр сортировки или поиска был выбран не верно! \nПрименён стандартный парметр по умолчанию!", "Ошибка при запросе к базе данных!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return $"SELECT * FROM products;";
            }
        }
    }

    public static class GetTypes
    {
        public static readonly List<string> ProductCategory = new List<string>();
        public static readonly List<string> ProductManufacturers = new List<string>();
        public static readonly List<string> ProductSupplyers = new List<string>();
        public static readonly List<string> ProductType = new List<string>();
        public static readonly List<string> ProductUnits = new List<string>();

        public static readonly List<string> UsersRoles = new List<string>();

        public static readonly List<string> OrderStatus = new List<string>();

        public static void Initial()
        {
            OrderStatus.Clear();
            UsersRoles.Clear();
            ProductCategory.Clear();
            ProductManufacturers.Clear();
            ProductSupplyers.Clear();
            ProductUnits.Clear();

            string[] OrdStat = DBHelper.tableGet("SELECT type FROM order_status ORDER BY id ASC;");
            foreach (string item in OrdStat)
            {
                OrderStatus.Add(item);
            }
            string[] UsRoles = DBHelper.tableGet("SELECT type FROM user_roles ORDER BY id ASC;");
            foreach (string item in UsRoles)
            {
                UsersRoles.Add(item);
            }
            string[] ProdCat = DBHelper.tableGet("SELECT type FROM product_categories ORDER BY id ASC;");
            foreach (string item in ProdCat)
            {
                ProductCategory.Add(item);
            }
            string[] ProdMan = DBHelper.tableGet("SELECT type FROM product_manufacturers ORDER BY id ASC;");
            foreach (string item in ProdMan)
            {
                ProductManufacturers.Add(item);
            }
            string[] ProdSup = DBHelper.tableGet("SELECT type FROM product_supplyers ORDER BY id ASC;");
            foreach (string item in ProdSup)
            {
                ProductSupplyers.Add(item);
            }
            string[] ProdUni = DBHelper.tableGet("SELECT type FROM product_unit_types ORDER BY id ASC;");
            foreach (string item in ProdUni)
            {
                ProductUnits.Add(item);
            }
        }

        public static string Search(string type, int item)
        {
            switch (type)
            {
                case "man":
                    return ProductManufacturers[item - 1];
                    break;
                case "sup":
                    return ProductSupplyers[item - 1];
                    break;
                case "cat":
                    return ProductCategory[item - 1];
                    break;  
                case "uni":
                    return ProductUnits[item - 1];
                    break;
                default:
                    return "";
                    break;
            }
        }

        public static int SearchNames(string type, string item)
        {
            switch (type)
            {
                case "man":
                    return ProductManufacturers.IndexOf(item);
                    break;
                case "sup":
                    return ProductSupplyers.IndexOf(item);
                    break;
                case "cat":
                    return ProductCategory.IndexOf(item);
                    break;
                case "uni":
                    return ProductUnits.IndexOf(item);
                    break;
                default:
                    return -1;
                    break;
            }
        }
    }
}
