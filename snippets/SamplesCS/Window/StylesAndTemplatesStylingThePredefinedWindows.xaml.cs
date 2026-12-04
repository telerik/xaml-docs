using Telerik.Windows.Controls;
using System.Windows;
using SamplesCS;
namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class StylesAndTemplatesStylingThePredefinedWindows : Window
    {
        public StylesAndTemplatesStylingThePredefinedWindows()
        {
            this.InitializeComponent();
            // >> radwindow-styles-and-templates-styling-the-predefined-windows-block_2-cs
            DialogParameters parameters = new DialogParameters();
            parameters.ContentStyle = this.Resources["RadAlertStyle"] as Style;
            parameters.Content = "Hello";
            RadWindow.Alert(parameters);
            // << radwindow-styles-and-templates-styling-the-predefined-windows-block_2-cs
        }

        void WrapperClass()
        {
            // >> radwindow-styles-and-templates-styling-the-predefined-windows-block_5-cs
            RadWindow.Alert(new DialogParameters()
            {
                Content = "Hello",
                IconTemplate = this.Resources["IconTemplate"] as DataTemplate
            });
            // << radwindow-styles-and-templates-styling-the-predefined-windows-block_5-cs

            // >> radwindow-styles-and-templates-styling-the-predefined-windows-block_8-cs
            RadWindow.Alert(new DialogParameters()
            {
                Content = "Hello",
                WindowStyle = App.Current.Resources["RadAlertWindowStyle"] as Style
            });
            // << radwindow-styles-and-templates-styling-the-predefined-windows-block_8-cs
        }
    }
}