using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media.Imaging;

namespace WpfApplication.SamplesCS.Webcam
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        // >> radwebcam-getting-started-block_2-cs
        RadWebCam radWebCam = new RadWebCam();
        // << radwebcam-getting-started-block_2-cs

        private void Block4Wrapper()
        {
            // >> radwebcam-getting-started-block_4-cs
            this.radWebCam.AutoStart = false;
            // << radwebcam-getting-started-block_4-cs
        }

        private void Block5Wrapper()
        {
            // >> radwebcam-getting-started-block_5-cs
            this.radWebCam.Stop();
            // << radwebcam-getting-started-block_5-cs
        }

        public class MainWindow : Window
        {
            private RadWebCam radWebCam = new RadWebCam();

            private void InitializeComponent() { }

            // >> radwebcam-getting-started-block_7-cs
            public MainWindow()
            {
                InitializeComponent();

                this.radWebCam.SnapshotTaken += RadWebCam_SnapshotTaken;
            }

            private void RadWebCam_SnapshotTaken(object sender, SnapshotTakenEventArgs e)
            {
                BitmapSource snapshot = e.Snapshot;
                // here you save the source to a file, in memory, or to show it in the UI
            }
            // << radwebcam-getting-started-block_7-cs
        }

    }
}