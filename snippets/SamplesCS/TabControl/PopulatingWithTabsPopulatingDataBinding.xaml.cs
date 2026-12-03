using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class PopulatingWithTabsPopulatingDataBinding : Window
    {
        public PopulatingWithTabsPopulatingDataBinding()
        {
            this.InitializeComponent();
            // >> radtabcontrol-populating-with-tabs-populating-data-binding-block_2-cs
            RadTabControl radTabControl = new RadTabControl();
            radTabControl.DataContext = new Collection<WordDocument>();
            // << radtabcontrol-populating-with-tabs-populating-data-binding-block_2-cs

            // >> radtabcontrol-populating-with-tabs-populating-data-binding-block_5-cs
            RadTabControl radTabControl2 = new RadTabControl();
            radTabControl2.ItemsSource = new Collection<Person>();
            radTabControl2.DisplayMemberPath = "Name";
            // << radtabcontrol-populating-with-tabs-populating-data-binding-block_5-cs
        }

        private class WordDocument
        {
        }
    }
}