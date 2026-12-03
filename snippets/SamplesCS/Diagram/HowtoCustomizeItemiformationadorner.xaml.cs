using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoCustomizeItemiformationadorner : Window
    {
        public HowtoCustomizeItemiformationadorner()
        {
            this.InitializeComponent();
        }


    }
    // >> raddiagram-howto-customize-itemiformationadorner-block_5-cs
    public class MyTemplateSelector : DataTemplateSelector
    {
        public DataTemplate SizeTemplate { get; set; }
        public DataTemplate PositionTemplate { get; set; }
        public DataTemplate RotationTemplate { get; set; }

        public override System.Windows.DataTemplate SelectTemplate(object item, System.Windows.DependencyObject container)
        {
            if (item is System.Windows.Point)
            {
                return this.PositionTemplate;
            }
            else if (item is System.Windows.Size)
            {
                return this.SizeTemplate;
            }
            else if (item is double)
            {
                return this.RotationTemplate;
            }
            else
            {
                return null;
            }
        }
    }
    // << raddiagram-howto-customize-itemiformationadorner-block_5-cs
}