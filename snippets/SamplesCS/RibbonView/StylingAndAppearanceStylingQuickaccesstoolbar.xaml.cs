using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class StylingAndAppearanceStylingQuickaccesstoolbar : Window
    {
        public StylingAndAppearanceStylingQuickaccesstoolbar()
        {
            this.InitializeComponent();
        }


    }

    // >> radribbonview-styling-and-appearance-styling-quickaccesstoolbar-block_2-cs
    public class QATItemContainerStyleSelector : StyleSelector
    {
        public Style SaveStyle { get; set; }
        public Style PrintStyle { get; set; }

        public override Style SelectStyle(object item, DependencyObject container)
        {
            var button = item as RadRibbonButton;
            if (button != null)
            {
                if (button.Text == "Save")
                {
                    return this.SaveStyle;
                }
                else if (button.Text == "Print")
                {
                    return this.PrintStyle;
                }
            }

            return base.SelectStyle(item, container);
        }
    }
    // << radribbonview-styling-and-appearance-styling-quickaccesstoolbar-block_2-cs
}