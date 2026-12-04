using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.LayoutControl;

namespace WpfApplication.SamplesCS.LayoutControl
{
    public partial class FeaturesToolboxLayoutcontroltoolbox : Window
    {
        public FeaturesToolboxLayoutcontroltoolbox()
        {
            this.InitializeComponent();
        }

        private LayoutControlToolBox layoutControlToolBox = new LayoutControlToolBox();

        public void SetupToolboxInCode()
        {
            // >> radlayoutcontrol-features-toolbox-layoutcontroltoolbox-example_2_setting_up_the_toolbox_in_code-cs
            RadLayoutControl layoutControl = new RadLayoutControl();
            var toolbox = new LayoutControlToolBox();
            toolbox.LayoutControl = layoutControl;
            layoutControl.AdditionalCanvasItems.Add(toolbox);
            // << radlayoutcontrol-features-toolbox-layoutcontroltoolbox-example_2_setting_up_the_toolbox_in_code-cs
        }

        public void SetIsOpen()
        {
            // >> radlayoutcontrol-features-toolbox-layoutcontroltoolbox-example_4_setting_the_isopen_property_in_code-cs
            layoutControlToolBox.IsOpen = true;
            // << radlayoutcontrol-features-toolbox-layoutcontroltoolbox-example_4_setting_the_isopen_property_in_code-cs
        }
    }
}