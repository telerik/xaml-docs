using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Filtering.Editors;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringHowToHowtoCustomizeTheDefaultFieldFilterEditor : Window
    {
        public FilteringHowToHowtoCustomizeTheDefaultFieldFilterEditor()
        {
            this.InitializeComponent();
        }

        // >> radgridview-filtering-how-to-howto-customize-the-default-field-filter-editor-block_1-cs
        private void OnRadGridViewFieldFilterEditorCreated(object sender, Telerik.Windows.Controls.GridView.EditorCreatedEventArgs e)
        {
            if (e.Column.UniqueName == "HireDate")
            {
                Telerik.Windows.Controls.RadDateTimePicker picker = e.Editor as Telerik.Windows.Controls.RadDateTimePicker;
                if (picker != null)
                {
                    picker.InputMode = Telerik.Windows.Controls.InputMode.DateTimePicker;
                }
            }
        }
        // << radgridview-filtering-how-to-howto-customize-the-default-field-filter-editor-block_1-cs        

        public class DummyClass1
        {
            // >> radgridview-filtering-how-to-howto-customize-the-default-field-filter-editor-block_2-cs
            private void OnRadGridViewFieldFilterEditorCreated(object sender, Telerik.Windows.Controls.GridView.EditorCreatedEventArgs e)
            {
                var stringFilterEditor = e.Editor as StringFilterEditor;

                if (stringFilterEditor != null)
                {
                    e.Editor.Loaded += (s1, e1) =>
                    {
                        var textBox = e.Editor.ChildrenOfType<TextBox>().Single();
                        textBox.TextChanged += (s2, e2) =>
                        {
                            textBox.GetBindingExpression(TextBox.TextProperty).UpdateSource();
                        };
                    };
                }
            }
            // << radgridview-filtering-how-to-howto-customize-the-default-field-filter-editor-block_2-cs
        }
    }
}