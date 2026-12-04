using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ComboBox
{
    public partial class HowtoEnableDisableRadcomboboxItems : Window
    {
        public HowtoEnableDisableRadcomboboxItems()
        {
            this.InitializeComponent();
        }




    }


    // >> radcombobox-howto-enable-disable-radcombobox-items-example_3_create_a_collection_of_objects-cs
    public class Item : ViewModelBase
    {
        public int Id { get; set; }
        public string Text { get; set; }
    }
    // << radcombobox-howto-enable-disable-radcombobox-items-example_3_create_a_collection_of_objects-cs
    // >> radcombobox-howto-enable-disable-radcombobox-items-example_4_create_the_viewmodel-cs
    public class MainViewModel : ViewModelBase
    {
        private ObservableCollection<Item> items;

        public ObservableCollection<Item> Items
        {
            get
            {
                if (this.items == null)
                {
                    this.items = new ObservableCollection<Item>();
                    for (int i = 0; i < 20; i++)
                    {
                        this.items.Add(new Item() { Id = i, Text = "Item " + i });
                    }
                }
                return this.items;
            }
        }
    }
    // << radcombobox-howto-enable-disable-radcombobox-items-example_4_create_the_viewmodel-cs
    // >> radcombobox-howto-enable-disable-radcombobox-items-example_6_create_a_custom_logic_class-xaml
    public class EnableDisableSelector : StyleSelector
    {
        public Style EnableStyle { get; set; }
        public Style DisableStyle { get; set; }

        public override Style SelectStyle(object item, DependencyObject container)
        {
            if ((item as Item).Id % 2 == 1)
                return this.DisableStyle;
            else
                return this.EnableStyle;
        }
    }
    // << radcombobox-howto-enable-disable-radcombobox-items-example_6_create_a_custom_logic_class-xaml
}