using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.NotifyIcon
{
    public partial class FeaturesTooltip : Window
    {
        public FeaturesTooltip()
        {
            this.InitializeComponent();
        }

        private void Block3Method()
        {
            // >> radnotifyicon-features-tooltip-block_3-cs

            var isOpen = this.icon.IsTooltipOpen;
            // << radnotifyicon-features-tooltip-block_3-cs
        }

    }
}