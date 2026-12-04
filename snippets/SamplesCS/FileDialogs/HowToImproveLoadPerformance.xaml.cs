using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Animation;
using Telerik.Windows.Controls.FileDialogs;
using System.Windows;

namespace WpfApplication.SamplesCS.FileDialogs
{
    public partial class HowToImproveLoadPerformance : Window
    {
        public HowToImproveLoadPerformance()
        {
            this.InitializeComponent();
        }

        private DialogWindowBase fileDialog;

        private void Example1Method()
        {
            // >> radfiledialogs-how-to-improve-load-performance-example_1_disable_animations_in_the_file_dialogs-cs
            AnimationManager.SetIsAnimationEnabled(fileDialog, false);
            // << radfiledialogs-how-to-improve-load-performance-example_1_disable_animations_in_the_file_dialogs-cs
        }
    }
}