using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Carousel
{
    public partial class HowToChangeScrollButtons : Window
    {
        public HowToChangeScrollButtons()
        {
            this.InitializeComponent();
        }

        // >> radcarousel-how-to-change-scroll-buttons-block_2-cs
        private void pageDownButton_Click(object sender, RoutedEventArgs e)
        {
            this.RadCarousel1.FindCarouselPanel().PageDown();
        }
        private void pageLeftButton_Click(object sender, RoutedEventArgs e)
        {
            this.RadCarousel1.FindCarouselPanel().MoveBy(-1);
        }
        private void pageRightButton_Click(object sender, RoutedEventArgs e)
        {
            this.RadCarousel1.FindCarouselPanel().MoveBy(1);
        }
        private void pageUpButton_Click(object sender, RoutedEventArgs e)
        {
            this.RadCarousel1.FindCarouselPanel().PageUp();
        }
        // << radcarousel-how-to-change-scroll-buttons-block_2-cs
    }
}