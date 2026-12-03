using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class FeaturesEnableDisableTabs : Window
    {
        public FeaturesEnableDisableTabs()
        {
            this.InitializeComponent();
            // >> radtabcontrol-features-enable-disable-tabs-block_2-cs
            RadTabItem newTabItem = new RadTabItem();
            newTabItem.Header = "Disabled Item";
            // Add the newly created tab item to
            // an existing tab control “tabControl”
            radTabControl.Items.Add(newTabItem);
            // Disable the newly created tab item
            newTabItem.IsEnabled = false;
            // << radtabcontrol-features-enable-disable-tabs-block_2-cs
        }



    }
}