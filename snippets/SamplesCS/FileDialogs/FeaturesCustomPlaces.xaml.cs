using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.FileDialogs
{
    public partial class FeaturesCustomPlaces : Window
    {
        public FeaturesCustomPlaces()
        {
            this.InitializeComponent();
        }

        private void Example1Method()
        {
            // >> radfiledialogs-features-custom-places-block_1-cs
            RadSaveFileDialog saveFileDialog = new RadSaveFileDialog();
            saveFileDialog.Owner = this;

            saveFileDialog.CustomPlaces.Add(@"C:\Users\currentuser\Desktop");
            saveFileDialog.CustomPlaces.Add(@"C:\Windows\System32");
            saveFileDialog.CustomPlaces.Add(@"C:\Program Files\");

            saveFileDialog.ShowDialog();
            // << radfiledialogs-features-custom-places-block_1-cs
        }
    }
}