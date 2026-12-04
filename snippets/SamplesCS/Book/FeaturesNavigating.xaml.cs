using Telerik.Windows.Controls;
using System;
using System.Windows;

namespace WpfApplication.SamplesCS.Book
{
    public partial class FeaturesNavigating : Window
    {
        public FeaturesNavigating()
        {
            this.InitializeComponent();
        }

        // >> radbook-features-navigating-block_2-cs
        private void NextButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            this.radBook1.RightPageIndex += 2;
        }
        // << radbook-features-navigating-block_2-cs
    }
}