using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using System;
using Telerik.Windows.Controls.ColorEditor;

namespace WpfApplication.SamplesCS.ColorEditor
{
    public partial class OverviewGettingStarted : Window
    {
        public OverviewGettingStarted()
        {
            this.InitializeComponent();
        }

        private void Example2()
        {
            // >> radcoloreditor-overview-getting-started-example_2_setting_the_selectedcolor_property_in_code_behind-cs
            RadColorEditor colorEditor = new RadColorEditor();
            colorEditor.SelectedColor = Colors.Red;
            // << radcoloreditor-overview-getting-started-example_2_setting_the_selectedcolor_property_in_code_behind-cs
        }
        private void colorEditor_SelectedColorChanged(object sender, ColorChangeEventArgs e)
        {
            Color selectedColor = e.Color;
        }


        private class Example4
        {
            RadColorEditor colorEditor = new RadColorEditor();
            // >> radcoloreditor-overview-getting-started-example_4_subscribing_to_selectedcolorchanged_event_in_code_behind-cs
            void SubscribeToSelectedColorChangedEvent()
            {
                this.colorEditor.SelectedColorChanged += new EventHandler<ColorChangeEventArgs>(colorEditor1_SelectedColorChanged);
            }
            private void colorEditor1_SelectedColorChanged(object sender, ColorChangeEventArgs e)
            {
                Color selectedColor = e.Color;
            }
            // << radcoloreditor-overview-getting-started-example_4_subscribing_to_selectedcolorchanged_event_in_code_behind-cs
        }
    }
}