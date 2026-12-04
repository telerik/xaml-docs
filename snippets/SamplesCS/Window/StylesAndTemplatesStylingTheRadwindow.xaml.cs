using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class StylesAndTemplatesStylingTheRadwindow : Window
    {
        public StylesAndTemplatesStylingTheRadwindow()
        {
            this.InitializeComponent();
        }

        private void ApplyCustomStyle()
        {
            // >> radwindow-styles-and-templates-styling-the-radwindow-block_2-cs
            RadWindow radWindow = new RadWindow();
            radWindow.Style = (Style)this.Resources["CustomRadWindowStyle"];
            // << radwindow-styles-and-templates-styling-the-radwindow-block_2-cs
        }

        private void ApplyCustomTemplate()
        {
            // >> radwindow-styles-and-templates-styling-the-radwindow-block_4-cs
            RadWindow radWindow = new RadWindow();
            radWindow.Template = (ControlTemplate)this.Resources["CustomRadWindowTemplate"];
            // << radwindow-styles-and-templates-styling-the-radwindow-block_4-cs
        }

    }
}