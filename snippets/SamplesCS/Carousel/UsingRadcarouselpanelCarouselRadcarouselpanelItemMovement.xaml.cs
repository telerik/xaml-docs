using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Carousel
{
    public partial class UsingRadcarouselpanelCarouselRadcarouselpanelItemMovement : Window
    {
        public UsingRadcarouselpanelCarouselRadcarouselpanelItemMovement()
        {
            this.InitializeComponent();
            // >> radcarousel-using-radcarouselpanel-carousel-radcarouselpanel-item-movement-block_2-cs
            this.Panel.MoveBy(2);
            // << radcarousel-using-radcarouselpanel-carousel-radcarouselpanel-item-movement-block_2-cs
        }


    }
}