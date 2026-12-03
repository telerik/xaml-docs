using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class StylesAndTemplatesStylingFilterrow : Window
    {
        public StylesAndTemplatesStylingFilterrow()
        {
            this.InitializeComponent();
        }

        // >> radgridview-styles-and-templates-styling-filterrow-example_3_setting_a_background_for_the_filtering_row_textbox-cs
        private void clubsGrid_FieldFilterEditorCreated(object sender, EditorCreatedEventArgs e)
        {
            if (e.Column.UniqueName == "StadiumCapacity")
            {
                TextBox txtBox = e.Editor as TextBox;
                if (txtBox != null)
                {
                    txtBox.Background = new SolidColorBrush(Colors.Yellow);
                }
            }
        }
        // << radgridview-styles-and-templates-styling-filterrow-example_3_setting_a_background_for_the_filtering_row_textbox-cs
    }
}