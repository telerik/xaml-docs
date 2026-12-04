using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesContextualTabs : Window
    {
        public FeaturesContextualTabs()
        {
            this.InitializeComponent();
            // >> radribbonview-features-contextual-tabs-block_12-cs
            this.ribbonView.IsMouseWheelTabScrollingEnabled = false;
            // << radribbonview-features-contextual-tabs-block_12-cs
        }

        // >> radribbonview-features-contextual-tabs-block_9-cs
        private void Group1Button_Click(object sender, RoutedEventArgs e)
        {
            if (!this.ContextualGroup3.IsActive)
                this.ContextualGroup3.IsActive = true;
            if (this.ContextualGroup4.IsActive)
                this.ContextualGroup4.IsActive = false;
        }
        private void Group2Button_Click(object sender, RoutedEventArgs e)
        {
            if (!this.ContextualGroup4.IsActive)
                this.ContextualGroup4.IsActive = true;
            if (this.ContextualGroup3.IsActive)
                this.ContextualGroup3.IsActive = false;
        }
        // << radribbonview-features-contextual-tabs-block_9-cs
    }
}