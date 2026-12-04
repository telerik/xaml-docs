using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class AppearanceCustomizingTabitems : Window
    {
        public AppearanceCustomizingTabitems()
        {
            this.InitializeComponent();
        }

        // >> radtabcontrol-appearance-customizing-tabitems-block_4-cs
        public class TabInfo
        {
            public string Header { get; set; }
            public string Content { get; set; }
        }
        // << radtabcontrol-appearance-customizing-tabitems-block_4-cs

        // >> radtabcontrol-appearance-customizing-tabitems-block_5-cs
        public void SetDataContext()
        {
            this.DataContext = new ObservableCollection<TabInfo>()
            {
               new TabInfo() { Header = "Home", Content="Home content" },
               new TabInfo() { Header = "Insert", Content="Insert content" },
               new TabInfo() { Header = "Settings", Content="Settings content" }
            };
        }
        // << radtabcontrol-appearance-customizing-tabitems-block_5-cs

    }
}