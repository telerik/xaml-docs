using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class AppearanceCustomizingSelectedTabContent : Window
    {
        public AppearanceCustomizingSelectedTabContent()
        {
            this.InitializeComponent();
        }

        // >> radtabcontrol-appearance-customizing-selected-tab-content-block_1-cs
        public class TabInfo
        {
            public string Header { get; set; }
            public string Content { get; set; }
        }
        // << radtabcontrol-appearance-customizing-selected-tab-content-block_1-cs

        // >> radtabcontrol-appearance-customizing-selected-tab-content-block_2-cs
        public void SetDataContext()
        {
            this.DataContext = new ObservableCollection<TabInfo>()
            {
               new TabInfo() { Header = "Home", Content="Home content" },
               new TabInfo() { Header = "Insert", Content="Insert content" },
               new TabInfo() { Header = "Settings", Content="Settings content" }
            };
        }
        // << radtabcontrol-appearance-customizing-selected-tab-content-block_2-cs

    }
}