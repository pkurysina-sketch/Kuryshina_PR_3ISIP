using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            RefreshCart();
        }

        private void RefreshCart()
        {
            CartList.ItemsSource = null;
            CartList.ItemsSource = CartManager.Cart;
            TotalText.Text = "Итого: " + CartManager.TotalSum.ToString("C");
        }

        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            if (CartManager.Cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста!");
                return;
            }
            NavigationService.Navigate(new CheckoutPage());
        }
    }
}

