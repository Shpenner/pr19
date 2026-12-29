using pr19.Classes;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace pr19.Pages
{
    public partial class Main : Page
    {
        public List<Item> items = new List<Item>();
        private Dictionary<Item, int> cart = new Dictionary<Item, int>();
        private int cartCount = 0;

        public Main()
        {
            InitializeComponent();

            items.Add(new Item("Шкаф", 20000, "shkaf.jpg"));
            items.Add(new Item("Кровать", 18000, "bed.jpg"));
            items.Add(new Item("Диван", 25000, "sofa.jpg"));
            items.Add(new Item("Тумбочка", 4500, "table.jpg"));
            items.Add(new Item("Стул", 3500, "chair.jpg"));

            LoadItems();
        }

        public void LoadItems()
        {
            parent.Children.Clear();

            foreach (Item item in items)
            {
                parent.Children.Add(new Elements.Item(item, AddToCart));
            }
        }

        private void AddToCart(Item item, int quantity)
        {
            if (quantity <= 0)
                return;

            if (cart.ContainsKey(item))
                cart[item] += quantity;
            else
                cart.Add(item, quantity);

            cartCount += quantity;
            cartButton.Content = "Корзина (" + cartCount + ")";
        }

        private void Cart_Click(object sender, RoutedEventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста", "Корзина");
                return;
            }

            long total = 0;
            StringBuilder result = new StringBuilder();

            foreach (var product in cart)
            {
                long sum = (long)product.Key.price * product.Value;
                total += sum;
                result.AppendLine(product.Key.name + " x " + product.Value + " = " + sum + " р.");
            }

            result.AppendLine();
            result.AppendLine("Итого: " + total + " р.");
            MessageBox.Show(result.ToString(), "Корзина");
        }
    }
}
