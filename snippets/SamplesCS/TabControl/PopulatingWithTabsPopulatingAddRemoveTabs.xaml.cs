using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class PopulatingWithTabsPopulatingAddRemoveTabs : Window
    {
        public PopulatingWithTabsPopulatingAddRemoveTabs()
        {
            this.InitializeComponent();
        }

        // >> radtabcontrol-populating-with-tabs-populating-add-remove-tabs-block_1-cs
        private void AddTab()
        {
            RadTabItem itemToAdd = new RadTabItem()
            {
                Header = "New Tab"
            };
            radTabControl.Items.Add(itemToAdd);
        }
        // << radtabcontrol-populating-with-tabs-populating-add-remove-tabs-block_1-cs

        // >> radtabcontrol-populating-with-tabs-populating-add-remove-tabs-block_3-cs
        private void RemoveTab(RadTabItem tabItemToRemove)
        {
            radTabControl.Items.Remove(tabItemToRemove);
        }
        // << radtabcontrol-populating-with-tabs-populating-add-remove-tabs-block_3-cs

    }
}