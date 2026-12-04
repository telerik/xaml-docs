using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Automation.Peers;

namespace WpfApplication.SamplesCS.Map
{
    public partial class PerformanceTips : Window
    {
        // >> radmap-performance-tips-block_1-cs

        public PerformanceTips()
        {
            AutomationManager.AutomationMode = AutomationMode.Disabled;
            this.InitializeComponent();
        }
        // << radmap-performance-tips-block_1-cs
    }
}