using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Webcam
{
    public partial class FeaturesSnapshots : Window
    {
        private RadWebCam radWebCam = new RadWebCam();

        public FeaturesSnapshots()
        {
            this.InitializeComponent();
        }

        private void Block4Wrapper()
        {
            // >> radwebcam-features-snapshots-block_4-cs
            this.radWebCam.PreviewSnapshots = false;
            // << radwebcam-features-snapshots-block_4-cs
        }

    }
}