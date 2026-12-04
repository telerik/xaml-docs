using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.NavigationView
{
    public partial class FeaturesIconAndIcontemplate : Window
    {
        public FeaturesIconAndIcontemplate()
        {
            this.InitializeComponent();
        }





    }
    // >> radnavigationview-features-icon-and-icontemplate-block_2-cs
    public class MainViewModel
    {
        private readonly string[] glyphStrings = new string[] { "&#xe501;", "&#xe13d;", "&#xe500;" };

        public ObservableCollection<NavigationItemModel> Items { get; set; }

        public MainViewModel()
        {
            this.Items = new ObservableCollection<NavigationItemModel>();

            for (int i = 1; i <= 3; i++)
            {
                var glyphString = this.glyphStrings[i - 1];
                this.Items.Add(new NavigationItemModel() { Title = "Item " + i, IconGlyph = glyphString });
            }
        }
    }

    public class NavigationItemModel
    {
        public string Title { get; set; }
        public string IconGlyph { get; set; }
    }
    // << radnavigationview-features-icon-and-icontemplate-block_2-cs
    // >> radnavigationview-features-icon-and-icontemplate-block_4-cs
    public class IconTemplateSelector : DataTemplateSelector
    {
        public DataTemplate TelerikWebUITemplate { get; set; }
        public DataTemplate WingdingsTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            var icon = item.ToString();
            if (icon.StartsWith("&#xe"))
            {
                return this.TelerikWebUITemplate;
            }
            else
            {
                return this.WingdingsTemplate;
            }
        }
    }
    // << radnavigationview-features-icon-and-icontemplate-block_4-cs
}