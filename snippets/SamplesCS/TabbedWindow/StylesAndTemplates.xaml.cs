using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using DataBinding;

namespace WpfApplication.SamplesCS.TabbedWindow
{
    public partial class StylesAndTemplates : Window
    {
        public StylesAndTemplates()
        {
            this.InitializeComponent();
        }
    }
    // >> radtabbedwindow-styles-and-templates-block_3-cs
    public class MyTabItemStyleSelector : StyleSelector
    {
        public Style ProgressStyle { get; set; }
        public Style NormalStyle { get; set; }

        public override Style SelectStyle(object item, DependencyObject container)
        {
            var tab = item as Tab;
            if (tab.Header.Contains("Progress"))
            {
                return this.ProgressStyle;
            }

            return this.NormalStyle;
        }
    }
    // << radtabbedwindow-styles-and-templates-block_3-cs
}