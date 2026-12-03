using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace WpfApplication.SamplesCS.Webcam
{
    public partial class HowToSaveSnapshotToFile : Window
    {
        private RadWebCam radWebCam = new RadWebCam();

        public HowToSaveSnapshotToFile()
        {
            this.InitializeComponent();
        }

        // >> radwebcam-how-to-save-snapshot-to-file-block_2-cs
        private void RadWebCam_SnapshotTaken(object sender, RoutedEventArgs e)
        {
            var args = (SnapshotTakenEventArgs)e;
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Images|*.png;*.bmp;*.jpg";
            dialog.DefaultExt = ".png";
            dialog.FilterIndex = 0;
            if (dialog.ShowDialog() == true)
            {
                using (var fileStream = dialog.OpenFile())
                {
                    BitmapEncoder encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(args.Snapshot));
                    encoder.Save(fileStream);
                }
            }
        }
        // << radwebcam-how-to-save-snapshot-to-file-block_2-cs

        private void Block3Wrapper()
        {
            // >> radwebcam-how-to-save-snapshot-to-file-block_3-cs
            this.radWebCam.TakeSnapshot();
            // << radwebcam-how-to-save-snapshot-to-file-block_3-cs
        }

    }
}