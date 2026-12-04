using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.MediaFoundation;

namespace WpfApplication.SamplesCS.Webcam
{
    public partial class FeaturesMediaInformation : Window
    {
        public FeaturesMediaInformation()
        {
            this.InitializeComponent();
        }

        private void Block1Wrapper()
        {
            // >> radwebcam-features-media-information-block_1-cs
            ReadOnlyCollection<MediaFoundationDeviceInfo> recordingDevices = RadWebCam.GetAudioCaptureDevices();
            // << radwebcam-features-media-information-block_1-cs
        }

        private void Block2Wrapper()
        {
            // >> radwebcam-features-media-information-block_2-cs
            ReadOnlyCollection<MediaFoundationDeviceInfo> videoDevices = RadWebCam.GetVideoCaptureDevices();
            // << radwebcam-features-media-information-block_2-cs
        }

        private void Block3Wrapper()
        {
            // >> radwebcam-features-media-information-block_3-cs
            ReadOnlyCollection<MediaFoundationDeviceInfo> videoDevices = RadWebCam.GetVideoCaptureDevices();
            ReadOnlyCollection<MediaFoundationVideoFormatInfo> videoFormats = RadWebCam.GetVideoFormats(videoDevices[0]);
            // << radwebcam-features-media-information-block_3-cs
        }

    }
}