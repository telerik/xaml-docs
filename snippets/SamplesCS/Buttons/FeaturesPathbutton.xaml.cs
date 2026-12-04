using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Buttons
{
    public partial class FeaturesPathbutton : Window
    {
        public FeaturesPathbutton()
        {
            this.InitializeComponent();
        }
        public void Example1()
        {
            // >> radbuttons-features-pathbutton-example_2_defining_a_button_in_code-cs
            RadPathButton pathButton = new RadPathButton() { PathGeometry = new EllipseGeometry() { RadiusX = 10, RadiusY = 10 } };
            // << radbuttons-features-pathbutton-example_2_defining_a_button_in_code-cs
        }

        public void Example2()
        {
            // >> radbuttons-features-pathbutton-example_3_setting_the_path_geometry_in_code-cs
            RadPathButton pathButton = new RadPathButton() { PathGeometry = GeometryParser.GetGeometry("M3,7L9,7L9,4L13,8L9,12L9,9L3,9z") };
            // << radbuttons-features-pathbutton-example_3_setting_the_path_geometry_in_code-cs
        }

        public void Example3()
        {
            // >> radbuttons-features-pathbutton-example_5_setting_the_content_position_in_code-cs
            RadPathButton pathButton = new RadPathButton() { Content = "Path button", ContentPlacement = Dock.Right };
            // << radbuttons-features-pathbutton-example_5_setting_the_content_position_in_code-cs
        }




    }
}