using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.FileDialogs
{
    public partial class FeaturesFiltering : Window
    {
        public FeaturesFiltering()
        {
            this.InitializeComponent();
        }

        private void Example1Method()
        {
            // >> radfiledialogs-features-filtering-example_1_set_filter_property_of_radopenfiledialog-cs
            RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
            openFileDialog.FileName = "Document";
            openFileDialog.Filter = @"Word Documents|*.doc|Excel Worksheets|*.xls;*.xlsx|" +
                                    @"PowerPoint Presentations|*.ppt" +
                                    @"|Office Files|*.doc;*.xls;*.xlsx;*.ppt" +
                                    @"|Image Files|*.jpg;*.png" +
                                    @"|Text Files|*.txt;" +
                                    @"|Archives Files|*.zip;*.rar" +
                                    @"|All Files|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.ShowDialog();
            // << radfiledialogs-features-filtering-example_1_set_filter_property_of_radopenfiledialog-cs
        }

        private void Example2Method()
        {
            // >> radfiledialogs-features-filtering-example_2_set_filter_property_of_radsavefiledialog-cs
            RadSaveFileDialog saveFileDialog = new RadSaveFileDialog();
            saveFileDialog.FileName = "Document";
            saveFileDialog.Filter = @"Word Documents|*.doc|Excel Worksheets|*.xls;*.xlsx|" +
                                    @"PowerPoint Presentations|*.ppt" +
                                    @"|Office Files|*.doc;*.xls;*.xlsx;*.ppt" +
                                    @"|Image Files|*.jpg;*.png" +
                                    @"|Text Files|*.txt;" +
                                    @"|Archives Files|*.zip;*.rar" +
                                    @"|All Files|*.*";
            saveFileDialog.FilterIndex = 2;
            saveFileDialog.ShowDialog();
            // << radfiledialogs-features-filtering-example_2_set_filter_property_of_radsavefiledialog-cs
        }
    }
}