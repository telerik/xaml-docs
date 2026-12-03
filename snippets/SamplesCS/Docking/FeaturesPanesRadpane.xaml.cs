using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class FeaturesPanesRadpane : Window
    {
        public FeaturesPanesRadpane()
        {
            this.InitializeComponent();
        }

        private void AddRadPanesToRadDocking()
        {
            // >> raddocking-features-panes-radpane-example_1_add_radpanes_to_raddocking-cs
            RadPane radPane1 = new RadPane();
            radPane1.Header = "Document 1";
            radPane1.Content = new TextBlock() { Text = "Some simple text here" };

            RadPane radPane2 = new RadPane();
            radPane2.Header = "Document 2";
            radPane2.Content = new TextBlock() { Text = "Some simple text here" };

            var radPaneGroup = new RadPaneGroup();
            radPaneGroup.Items.Add(radPane1);
            radPaneGroup.Items.Add(radPane2);
            var radSplitContainer = new RadSplitContainer();
            radSplitContainer.Items.Add(radPaneGroup);
            radDocking.Items.Add(radSplitContainer);
            // << raddocking-features-panes-radpane-example_1_add_radpanes_to_raddocking-cs
        }
    }
}