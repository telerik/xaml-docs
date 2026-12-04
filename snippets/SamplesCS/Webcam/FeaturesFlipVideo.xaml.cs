using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Webcam
{
    public partial class FeaturesFlipVideo : Window
    {
        private RadWebCam radWebCam = new RadWebCam();

        public FeaturesFlipVideo()
        {
            this.InitializeComponent();
        }

        private void Block2Wrapper()
        {
            // >> radwebcam-features-flip-video-block_2-cs
            this.radWebCam.FlipVertically = true;
            this.radWebCam.FlipHorizontally = true;
            // << radwebcam-features-flip-video-block_2-cs
        }

    }
}