using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.OfficeNavigationBar
{
    public partial class CustomContent : Window
    {
        public CustomContent()
        {
            this.InitializeComponent();
        }

    }
}

namespace WpfApplication.SamplesCS.OfficeNavigationBar.CustomContentModels
{
    // >> radofficenavigationbar-custom-content-block_3-cs
    public class ItemModel
    {
        public string Name { get; set; }
        public string GlyphString { get; set; }
    }
    // << radofficenavigationbar-custom-content-block_3-cs

    // >> radofficenavigationbar-custom-content-block_4-cs
    public class ItemsViewModel
    {
        public ItemsViewModel()
        {
            this.ItemModels = new ObservableCollection<ItemModel>
            {
                new ItemModel() { Name = "Mail", GlyphString = "xe809" },
                new ItemModel() { Name = "Calendar", GlyphString = "No glyph" },
            };
        }

        public ObservableCollection<ItemModel> ItemModels { get; set; }
    }
    // << radofficenavigationbar-custom-content-block_4-cs

    // >> radofficenavigationbar-custom-content-block_5-cs
    public class GlyphContentTemplateSelector : DataTemplateSelector
    {
        public DataTemplate GlyphDataTemplate { get; set; }
        public DataTemplate DefaultDataTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            ItemModel itemModel = (ItemModel)item;

            if (itemModel.GlyphString == "No glyph")
            {
                return this.DefaultDataTemplate;
            }

            return this.GlyphDataTemplate;
        }
    }
    // << radofficenavigationbar-custom-content-block_5-cs
}