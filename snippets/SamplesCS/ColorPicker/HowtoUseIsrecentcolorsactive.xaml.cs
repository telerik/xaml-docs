using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ColorPicker
{
    public partial class HowtoUseIsrecentcolorsactive : Window
    {
        public HowtoUseIsrecentcolorsactive()
        {
            this.InitializeComponent();
        }

        // >> radcolorpicker-howto-use-isrecentcolorsactive-block_3-cs
        private void RadButton_Click(object sender, RoutedEventArgs e)
        {
            this.xColorPicker.IsDropDownOpen = false;
            this.xExpander.Opacity = 1;
            this.xExpander.IsExpanded = true;
        }
        // << radcolorpicker-howto-use-isrecentcolorsactive-block_3-cs

        // >> radcolorpicker-howto-use-isrecentcolorsactive-block_4-cs
        private void OK_RadButton_Click(object sender, RoutedEventArgs e)
        {
            this.xColorPicker.SelectedColor = this.xColorEditor.SelectedColor;
            this.xExpander.IsExpanded = false;
            this.xExpander.Opacity = 0;
            this.xColorPicker.IsDropDownOpen = true;
        }
        // << radcolorpicker-howto-use-isrecentcolorsactive-block_4-cs
    }
}