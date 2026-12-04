using Telerik.Windows.Controls;
using System;
using System.Windows;

namespace WpfApplication.SamplesCS.Book
{
    public partial class FeaturesEvents : Window
    {
        public FeaturesEvents()
        {
            this.InitializeComponent();
        }

        private void RadBook_FoldActivated(object sender, Telerik.Windows.Controls.FoldEventArgs e)
        {

        }

        private void RadBook1_FoldDeactivated(object sender, Telerik.Windows.Controls.FoldEventArgs e)
        {

        }

        private void RadBook1_PageChanged(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {

        }

        private void RadBook1_PageFlipEnded(object sender, Telerik.Windows.Controls.PageFlipEventArgs e)
        {

        }

        private void RadBook1_PageFlipStarted(object sender, Telerik.Windows.Controls.PageFlipEventArgs e)
        {

        }

        private void RadBook1_PreviewPageFlipStarted(object sender, Telerik.Windows.Controls.PageFlipEventArgs e)
        {

        }
    }
}