using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ColorEditor;

namespace WpfApplication.SamplesCS.ColorEditor
{
    public partial class FeaturesActivesections : Window
    {
        public FeaturesActivesections()
        {
            this.InitializeComponent();
        }

        private RadColorEditor colorEditor;

        private void Block2()
        {
            // >> radcoloreditor-features-activesections-block_2-cs
            this.colorEditor.ActiveSections = ActiveSectionTypes.HueSaturationPad | ActiveSectionTypes.LuminancePad | ActiveSectionTypes.ColorModesPanel;
            // << radcoloreditor-features-activesections-block_2-cs
        }
    }
}