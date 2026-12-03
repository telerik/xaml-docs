using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class GettingStartedGettingStarted : Window
    {
        public GettingStartedGettingStarted()
        {
            this.InitializeComponent();

            // >> radtabcontrol-getting-started-getting-started-block_3-cs
            RadTabControl tabControl = new RadTabControl();
            tabControl.Items.Add(new RadTabItem() { Header = "Tab 1" });
            tabControl.Items.Add(new RadTabItem() { Header = "Tab 2" });
            tabControl.Items.Add(new RadTabItem() { Header = "Tab 3" });
            tabControl.Items.Add(new RadTabItem() { Header = "Tab 4" });
            // << radtabcontrol-getting-started-getting-started-block_3-cs
            // >> radtabcontrol-getting-started-getting-started-block_9-cs
            var source = new ObservableCollection<TabItemModel>()
            {
                new TabItemModel()
                {
                    Header = "Tab 1",
                    Content = "The content of tab 1",
                },
                new TabItemModel()
                {
                    Header = "Tab 2",
                    Content = "The content of tab 2",
                },
                new TabItemModel()
                {
                    Header = "Tab 3",
                    Content = "The content of tab 4",
                },
            };
            tabControl.DataContext = source;
            // << radtabcontrol-getting-started-getting-started-block_9-cs
        }


        // >> radtabcontrol-getting-started-getting-started-block_7-cs
        public class TabItemModel
        {
            public string Header { get; set; }
            public string Content { get; set; }
        }
        // << radtabcontrol-getting-started-getting-started-block_7-cs



    }
}