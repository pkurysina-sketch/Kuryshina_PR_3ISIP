using System;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;

namespace WpfApp1
{
    public partial class CheckoutPage : Page
    {
        public CheckoutPage()
        {
            InitializeComponent();
            OrderItemsList.ItemsSource = CartManager.Cart;
            FinalTotal.Text = "Общая сумма: " + CartManager.TotalSum.ToString("C");
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameBox.Text) ||
                string.IsNullOrWhiteSpace(EmailBox.Text) ||
                string.IsNullOrWhiteSpace(AddressBox.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            try
            {
                // Создаем заказ
                Orders newOrder = new Orders();
                newOrder.FullName = FullNameBox.Text;
                newOrder.Email = EmailBox.Text;
                newOrder.Address = AddressBox.Text;
                newOrder.OrderDate = DateTime.Now.ToString("yyyy-MM-dd");
                newOrder.TotalPrice = (int)CartManager.TotalSum;

                Core.Context.Orders.Add(newOrder);
                Core.Context.SaveChanges(); // Сохраняем, чтобы получить ID

                foreach (Products p in CartManager.Cart)
                {
                    OrderProduct op = new OrderProduct();
                    op.OrderId = newOrder.Id;
                    op.ProductId = p.Id;
                    op.Quantity = 1;
                    op.PriceAtPurchase = (int)p.Price;

                    Core.Context.OrderProduct.Add(op);
                }

                Core.Context.SaveChanges();

                CartManager.Clear();
                MessageBox.Show("Заказ успешно оформлен!");
                NavigationService.Navigate(new ProductsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }
    }
}

