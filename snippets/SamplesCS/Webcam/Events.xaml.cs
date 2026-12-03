using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media.Imaging;

namespace WpfApplication.SamplesCS.Webcam
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        public class Block1Container
        {
            public class MainWindow : Window
            {
                private RadWebCam radWebCam = new RadWebCam();

                private void InitializeComponent() { }

                // >> radwebcam-events-block_1-cs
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
                // << radwebcam-events-block_1-cs
            }
        }

        public class Block2Container
        {
            public class MainWindow : Window
            {
                private RadWebCam radWebCam = new RadWebCam();

                private void InitializeComponent() { }

                // >> radwebcam-events-block_2-cs
                public MainWindow()
                {
                    InitializeComponent();
                    this.radWebCam.CameraError += RadWebCam_CameraError;
                }

                private void RadWebCam_CameraError(object sender, CameraErrorEventArgs e)
                {
                    if (e.Error.ErrorState == CameraErrorState.NoCamera)
                    {
                        e.Error.Message = "Cannot detect a camera device.";
                    }
                }
                // << radwebcam-events-block_2-cs
            }
        }

        public class Block3Container
        {
            public class MainWindow : Window
            {
                private RadWebCam radWebCam = new RadWebCam();
                private RadWebCam webCam = new RadWebCam();

                private void InitializeComponent() { }

                // >> radwebcam-events-block_3-cs
                public MainWindow()
                {
                    InitializeComponent();
                    this.radWebCam.RecordingStarted += RadWebCam_RecordingStarted;
                }

                private void RadWebCam_RecordingStarted(object sender, RecordingStartedEventArgs e)
                {
                    MessageBoxResult result = MessageBox.Show("The video will be recorded at " + this.webCam.RecordingFilePath + "\n\rDo you want to start recording?", "Start Video Recording", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    e.Cancel = result != MessageBoxResult.Yes;
                }
                // << radwebcam-events-block_3-cs
            }
        }

    }
}