using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System;

namespace WpfApplication.SamplesCS.Slider
{
    public partial class CustomizingStyles : Window
    {
        public CustomizingStyles()
        {
            this.InitializeComponent();
        }
    }

    // >> radslider-customizing-styles-block_11-cs
    public class TickTemplateSelector : DataTemplateSelector
    {
        public DataTemplate EllipseTemplate { get; set; }
        public DataTemplate EmptyTemplate { get; set; }
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            double tick = Convert.ToDouble(item);
            if (tick % 4 == 0.0)
            {
                return EllipseTemplate;
            }
            else
            {
                return EmptyTemplate;
            }
        }
    }
    // << radslider-customizing-styles-block_11-cs

}