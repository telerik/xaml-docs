using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.MediaFoundation;

namespace WpfApplication.SamplesCS.Webcam
{
    public partial class FeaturesStartCameraManually : Window
    {
        private RadWebCam radWebCam = new RadWebCam();

        public FeaturesStartCameraManually()
        {
            this.InitializeComponent();
        }

        private void Block2Wrapper()
        {
            // >> radwebcam-features-start-camera-manually-block_2-cs
            this.radWebCam.Start();
            // << radwebcam-features-start-camera-manually-block_2-cs
        }

        private void Block3Wrapper()
        {
            // >> radwebcam-features-start-camera-manually-block_3-cs
            ReadOnlyCollection<MediaFoundationDeviceInfo> videoDevices = RadWebCam.GetVideoCaptureDevices();
            ReadOnlyCollection<MediaFoundationVideoFormatInfo> videoFormats = RadWebCam.GetVideoFormats(videoDevices[0]);
            this.radWebCam.Initialize(videoDevices[0], videoFormats[0]);
            this.radWebCam.Start();
            // << radwebcam-features-start-camera-manually-block_3-cs
        }

        private void Block4Wrapper()
        {
            // >> radwebcam-features-start-camera-manually-block_4-cs
            ReadOnlyCollection<MediaFoundationDeviceInfo> videoDevices = RadWebCam.GetVideoCaptureDevices();
            ReadOnlyCollection<MediaFoundationVideoFormatInfo> videoFormats = RadWebCam.GetVideoFormats(videoDevices[0]);
            ReadOnlyCollection<MediaFoundationDeviceInfo> recordingDevices = RadWebCam.GetAudioCaptureDevices();
            this.radWebCam.Initialize(videoDevices[0], videoFormats[0], recordingDevices[0]);
            this.radWebCam.Start();
            // << radwebcam-features-start-camera-manually-block_4-cs
        }

        private void Block5Wrapper()
        {
            // >> radwebcam-features-start-camera-manually-block_5-cs
            this.radWebCam.Stop();
            // << radwebcam-features-start-camera-manually-block_5-cs
        }

        private void Block6Wrapper()
        {
            // >> radwebcam-features-start-camera-manually-block_6-cs
            this.radWebCam.ShutDown();
            // << radwebcam-features-start-camera-manually-block_6-cs
        }

    }
}