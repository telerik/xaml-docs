using Telerik.Windows.Controls;
using System.Windows;
using System.Diagnostics;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class EventsOverview : Window
    {
        public EventsOverview()
        {
            this.InitializeComponent();
        }

        // >> radrichtextbox-events-overview-block_1-cs
        private void RadRichTextBox_HyperlinkClicked(object sender, HyperlinkClickedEventArgs e)
        {
            var link = e.URL;
            if (link.EndsWith("exe"))
            {
                e.Handled = true;
                MessageBoxResult Result = MessageBox.Show("You are about to open an executable file. Do you want to proceed", "Possible unsafe link", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (Result == MessageBoxResult.Yes)
                {
                    Process.Start(new ProcessStartInfo()
                    {
                        FileName = link,
                        UseShellExecute = true
                    });
                }
            }
        }
        // << radrichtextbox-events-overview-block_1-cs

    }
}