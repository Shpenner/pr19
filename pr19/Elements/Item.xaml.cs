using System;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace pr19.Elements
{
    public partial class Item : UserControl
    {
        public Item(Classes.Item item)
        {
            InitializeComponent();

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

                price.Content = item.price;
                name.Content = item.name;
            }

        }
    }
}
