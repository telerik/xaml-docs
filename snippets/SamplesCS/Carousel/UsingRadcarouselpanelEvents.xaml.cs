using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Carousel
{
    public partial class UsingRadcarouselpanelEvents : Window
    {
        public UsingRadcarouselpanelEvents()
        {
            this.InitializeComponent();
        }

        // >> radcarousel-using-radcarouselpanel-events-block_2-cs
        private void MyCarousel_SelectedIsTopItem(object sender, RoutedEventArgs e)
        {
        }

        private void RadCarouselPanel_TopContainerChanged(object sender, RoutedEventArgs e)
        {
        }

        private void RadCarouselPanel_IsAnimatingChanged(object sender, RoutedEventArgs e)
        {
        }
        // << radcarousel-using-radcarouselpanel-events-block_2-cs
    }
}