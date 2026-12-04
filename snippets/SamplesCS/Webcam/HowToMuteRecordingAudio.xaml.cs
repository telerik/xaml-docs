using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.MediaFoundation;

namespace WpfApplication.SamplesCS.Webcam
{
    public partial class HowToMuteRecordingAudio : Window
    {
        private RadWebCam radWebCam = new RadWebCam();

        public HowToMuteRecordingAudio()
        {
            this.InitializeComponent();
        }

        // >> radwebcam-how-to-mute-recording-audio-block_2-cs
        private void RadWebcam_Loaded(object sender, RoutedEventArgs e)
        {
            ReadOnlyCollection<MediaFoundationDeviceInfo> videoDevices = RadWebCam.GetVideoCaptureDevices();
            ReadOnlyCollection<MediaFoundationVideoFormatInfo> videoFormats = RadWebCam.GetVideoFormats(videoDevices[0]);
            this.radWebCam.Initialize(videoDevices[0], videoFormats[0], null);
            this.radWebCam.Start();
        }
        // << radwebcam-how-to-mute-recording-audio-block_2-cs

    }
}