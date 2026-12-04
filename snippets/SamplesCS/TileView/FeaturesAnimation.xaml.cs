using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.TileView
{
    public partial class FeaturesAnimation : Window
    {
        public FeaturesAnimation()
        {
            this.InitializeComponent();
            // >> radtileview-features-animation-block_3-cs
            tileView.ReorderingDuration = TimeSpan.FromSeconds(2);
            // << radtileview-features-animation-block_3-cs
        }



    }
}