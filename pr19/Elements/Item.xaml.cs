using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace pr19.Elements
{
    public partial class Item : UserControl
    {
        private Classes.Item item;
        private Action<Classes.Item, int> addToCart;
        private int quantity = 0;

        public Item(Classes.Item item, Action<Classes.Item, int> addToCart)
        {
            InitializeComponent();

            this.item = item;
            this.addToCart = addToCart;

            if (item != null)
            {
                try
                {
                    image.Source = new BitmapImage(new Uri("pack://application:,,,/pr19;component/Image/" + item.src));
                }
                catch (IOException)
                {
                    image.Source = new BitmapImage(new Uri("pack://application:,,,/pr19;component/Image/placeholder.png"));
                }

                price.Content = item.price + " р.";
                name.Content = item.name;
            }
        }

        private void Plus_Click(object sender, RoutedEventArgs e)
        {
            if (quantity < 99)
                quantity++;

            quantityBox.Text = quantity.ToString();
        }

        private void Minus_Click(object sender, RoutedEventArgs e)
        {
            if (quantity > 0)
                quantity--;

            quantityBox.Text = quantity.ToString();
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (quantity == 0 || item == null)
                return;

            addToCart(item, quantity);
            quantity = 0;
            quantityBox.Text = quantity.ToString();
        }
    }
}
