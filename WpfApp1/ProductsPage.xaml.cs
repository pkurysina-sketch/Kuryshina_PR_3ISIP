using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;

namespace WpfApp1
{
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            ProductsList.ItemsSource = Core.Context.Products.ToList();
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            // Берем объект из DataContext кнопки, а не из Tag
            var product = btn.DataContext as Products;

            if (product != null)
            {
                CartManager.Add(product);
                MessageBox.Show(product.Name + " добавлен в корзину!");
            }
            else
            {
                MessageBox.Show("Не удалось определить товар.");
            }
        }
    }
}

