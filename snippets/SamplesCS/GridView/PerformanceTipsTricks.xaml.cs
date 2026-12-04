using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Automation.Peers;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class PerformanceTipsTricks : Window
    {
        public PerformanceTipsTricks()
        {
            this.InitializeComponent();
        }

        // >> radgridview-performance-tips-tricks-setting_the_maxcachedpeerssize_property_after_the_data_is_loaded_and_the_radgridview_automation_peer_are_created-cs
        private void RadGridView_DataLoaded(object sender, EventArgs e)
        {
            var peer = RadGridViewAutomationPeer.FromElement((RadGridView)sender) as RadGridViewAutomationPeer;
            if (peer != null)
            {
                peer.MaxCachedPeersSize = 100;
            }
        }
        // << radgridview-performance-tips-tricks-setting_the_maxcachedpeerssize_property_after_the_data_is_loaded_and_the_radgridview_automation_peer_are_created-cs
    }
}