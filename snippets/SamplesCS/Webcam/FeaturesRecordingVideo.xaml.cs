using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.IO;

namespace WpfApplication.SamplesCS.Webcam
{
    public partial class FeaturesRecordingVideo : Window
    {
        private RadWebCam radWebCam = new RadWebCam();

        public FeaturesRecordingVideo()
        {
            this.InitializeComponent();
        }

        private void Block2Wrapper()
        {
            // >> radwebcam-features-recording-video-block_2-cs
            string videoFileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "video.mp4");

            // If there is no "video.mp4" file, such file will get created. If the file exists, it will get overridden.
            radWebCam.RecordingFilePath = videoFileName;

            radWebCam.StartRecording();
            // << radwebcam-features-recording-video-block_2-cs
        }

        private void Block3Wrapper()
        {
            // >> radwebcam-features-recording-video-block_3-cs
            radWebCam.StopRecording();
            // << radwebcam-features-recording-video-block_3-cs
        }

        private void Block5Wrapper()
        {
            // >> radwebcam-features-recording-video-block_5-cs
            this.radWebCam.VideoRecordingElapsedTimeFormat = "ss";
            // << radwebcam-features-recording-video-block_5-cs
        }

    }
}