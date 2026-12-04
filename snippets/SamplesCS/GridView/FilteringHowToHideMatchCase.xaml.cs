using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Filtering.Editors;
using System.Windows.Controls.Primitives;
using System.Linq;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringHowToHideMatchCase : Window
    {
        public FilteringHowToHideMatchCase()
        {
            this.InitializeComponent();
        }

        // >> radgridview-filtering-how-to-hide-match-case-block_1-cs
        private void gridView_FieldFilterEditorCreated2(object sender, Telerik.Windows.Controls.GridView.EditorCreatedEventArgs e)
        {
            //get the StringFilterEditor in your RadGridView
            var stringFilterEditor = e.Editor as StringFilterEditor;
            if (stringFilterEditor != null)
            {
                stringFilterEditor.MatchCaseVisibility = Visibility.Hidden;
            }
        }
        // << radgridview-filtering-how-to-hide-match-case-block_1-cs

        // >> radgridview-filtering-how-to-hide-match-case-block_2-cs
        private void gridView_FieldFilterEditorCreated(object sender, Telerik.Windows.Controls.GridView.EditorCreatedEventArgs e)
        {
            //get the StringFilterEditor in your RadGridView
            var stringFilterEditor = e.Editor as StringFilterEditor;
            if (stringFilterEditor != null)
            {
                stringFilterEditor.Loaded += new RoutedEventHandler(stringFilterEditor_Loaded);
            }
        }

        private void stringFilterEditor_Loaded(object sender, RoutedEventArgs e)
        {
            //Hide the Match case toogle button in its Loaded event
            ((StringFilterEditor)sender).ChildrenOfType<ToggleButton>().FirstOrDefault().Visibility = Visibility.Collapsed;
        }
        // << radgridview-filtering-how-to-hide-match-case-block_2-cs
    }
}