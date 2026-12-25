using pr19.Classes;
using System.Windows.Controls;

namespace pr19.Pages
{
    public partial class Main : Page
    {
        public List<Item> items = new List<Item>();
        public Main()
        {
            InitializeComponent();

            items.Add(new Item("Шкаф", 20000, "shkaf.jpg"));

            LoadItems();
        }

        public void LoadItems()
        {
            parent.Children.Clear();

            foreach (Item item in items)
            {
                parent.Children.Add(new Elements.Item(item));
            }
        }
    }
}
