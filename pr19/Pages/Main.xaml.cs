using pr19.Classes;
using System.Collections.Generic;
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
                parent.Children.Add(new Elements.Item(item));
            }
        }
    }
}
