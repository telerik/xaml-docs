using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.FileDialogs
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        private Window theHostWindowInstance;

        private void Example1Method()
        {
            // >> radfiledialogs-getting-started-example_1_opening_a_dialog-cs
            RadOpenFileDialog openFileDialog = new RadOpenFileDialog();
            openFileDialog.Owner = theHostWindowInstance;
            openFileDialog.ShowDialog();
            if (openFileDialog.DialogResult == true)
            {
                string selectedFileName = openFileDialog.FileName;
            }
            // << radfiledialogs-getting-started-example_1_opening_a_dialog-cs
        }
    }
}