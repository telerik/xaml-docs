using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class HowToClosePanes : Window
    {
        public HowToClosePanes()
        {
            this.InitializeComponent();
        }

        private RadPaneGroup radPaneGroup = new RadPaneGroup();

        private void SetIsHidden()
        {
            // >> raddocking-how-to-close-panes-example_1_set_ishidden-cs
            radPane.IsHidden = true;
            // << raddocking-how-to-close-panes-example_1_set_ishidden-cs
        }

        private void SetCloseTabsOnMouseMiddleButtonDown()
        {
            // >> raddocking-how-to-close-panes-example_2_set_closetabsonmousemiddlebuttondown-cs
            radPaneGroup.CloseTabsOnMouseMiddleButtonDown = true;
            // << raddocking-how-to-close-panes-example_2_set_closetabsonmousemiddlebuttondown-cs
        }
    }
}