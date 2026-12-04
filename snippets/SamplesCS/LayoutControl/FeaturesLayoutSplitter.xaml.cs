using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.LayoutControl;

namespace WpfApplication.SamplesCS.LayoutControl
{
    public partial class FeaturesLayoutSplitter : Window
    {
        public FeaturesLayoutSplitter()
        {
            this.InitializeComponent();
        }

        private RadLayoutControl layoutControl = new RadLayoutControl();

        public void AddSplitter()
        {
            // >> radlayoutcontrol-features-layout-splitter-example_2_defining_the_splitter_in_code-cs
            LayoutControlSplitter splitter = new LayoutControlSplitter();
            this.layoutControl.Items.Add(splitter);
            // << radlayoutcontrol-features-layout-splitter-example_2_defining_the_splitter_in_code-cs
        }
    }
}