using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Webcam
{
    public partial class FeaturesErrors : Window
    {
        public FeaturesErrors()
        {
            this.InitializeComponent();
        }

        public class MainWindow : Window
        {
            private RadWebCam radWebCam = new RadWebCam();

            private void InitializeComponent() { }

            // >> radwebcam-features-errors-block_1-cs
            public MainWindow()
            {
                InitializeComponent();
                this.radWebCam.CameraError += RadWebCam_CameraError;
            }

            private void RadWebCam_CameraError(object sender, RoutedEventArgs e)
            {
                var args = (CameraErrorEventArgs)e;
                if (args.Error.ErrorState == CameraErrorState.NoCamera)
                {
                    args.Error.Message = "Cannot detect a camera device.";
                }
            }
            // << radwebcam-features-errors-block_1-cs
        }

    }
}