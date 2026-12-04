using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows;
using Telerik.Windows.Input.Touch;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.Touchmanager
{
    public partial class GettingStarted : Window
    {

        public GettingStarted()
        {
            this.InitializeComponent();
        }

        private void Block2Wrapper()
        {
            // >> touchmanager-getting-started-block_2-cs
            TouchManager.AddSwipeStartedEventHandler(this.galleryContainer, new TouchEventHandler(OnGallerySwipeStarted));
            TouchManager.AddSwipeEventHandler(this.galleryContainer, new SwipeEventHandler(OnGallerySwipe));
            TouchManager.AddSwipeFinishedEventHandler(this.galleryContainer, new TouchEventHandler(OnGallerySwipeFinished));

            TouchManager.AddSwipeInertiaStartedEventHandler(this.galleryContainer, new RadRoutedEventHandler(OnGallerySwipeInertiaStarted));
            TouchManager.AddSwipeInertiaEventHandler(this.galleryContainer, new SwipeInertiaEventHandler(OnGallerySwipeInertia));
            TouchManager.AddSwipeInertiaFinishedEventHandler(this.galleryContainer, new RadRoutedEventHandler(OnGallerySwipeInertiaFinished));
            // << touchmanager-getting-started-block_2-cs
        }

        // >> touchmanager-getting-started-block_4-cs
        private void OnGallerySwipe(object sender, SwipeEventArgs args)
        {
            args.Handled = true;
            this.MoveGallery(args.HorizontalChange);
        }

        private void OnGallerySwipeInertia(object sender, SwipeInertiaEventArgs args)
        {
            args.Handled = true;
            this.MoveGallery(args.HorizontalChange);
        }

        private void MoveGallery(double horizontalOffset)
        {
            var margin = this.galleryPanel.Margin;
            var newLeft = margin.Left + horizontalOffset;
            newLeft = Math.Min(newLeft, 0);
            newLeft = Math.Max(newLeft, this.galleryContainer.ActualWidth - this.galleryPanel.ActualWidth);
            this.galleryPanel.Margin = new Thickness(newLeft, margin.Top, margin.Right, margin.Bottom);
        }
        // << touchmanager-getting-started-block_4-cs

        // >> touchmanager-getting-started-block_6-cs
        private void OnGallerySwipeStarted(object sender, TouchEventArgs args)
        {
            args.Handled = true;
        }

        private void OnGallerySwipeFinished(object sender, TouchEventArgs args)
        {
            args.Handled = true;
        }

        private void OnGallerySwipeInertiaStarted(object sender, RadRoutedEventArgs e)
        {
            e.Handled = true;
        }

        private void OnGallerySwipeInertiaFinished(object sender, RadRoutedEventArgs e)
        {
            e.Handled = true;
        }
        // << touchmanager-getting-started-block_6-cs

    }
}