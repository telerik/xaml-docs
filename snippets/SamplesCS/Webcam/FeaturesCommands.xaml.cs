using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.Webcam
{
    public partial class FeaturesCommands : Window
    {
        public FeaturesCommands()
        {
            this.InitializeComponent();
        }

        // >> radwebcam-features-commands-block_2-cs
        public void RegisterCommand()
        {
            CommandBinding commandBinding = new CommandBinding(RadWebCamCommands.ToggleRecording, OnToggleRecordingExecuted, OnToggleRecordingCanExecute);
            CommandManager.RegisterClassCommandBinding(typeof(RadWebCam), commandBinding);
        }

        private static void OnToggleRecordingCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            RadWebCam webCam = sender as RadWebCam;
            e.CanExecute = webCam != null && !string.IsNullOrEmpty(webCam.RecordingFilePath);
        }

        private static void OnToggleRecordingExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            RadWebCam webCam = (RadWebCam)sender;

            // Note that in order to use RadWindow you will need to add a reference to "Telerik.Windows.Controls.Navigation.dll" and "Telerik.Windows.Data.dll"
            RadWindow.Confirm("Are you sure?", (s, args) =>
            {
                if (args.DialogResult == true)
                {
                    webCam.IsRecording ^= true;
                }
            });
            webCam.IsRecording ^= true;
        }
        // << radwebcam-features-commands-block_2-cs

    }
}