using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Input.Touch;

namespace WpfApplication.SamplesCS.Touchmanager
{
    public partial class Features : Window
    {
        private UIElement element;

        public Features()
        {
            this.InitializeComponent();
        }

        // >> touchmanager-features-block_1-cs
        public partial class App : Application
        {
            protected override void OnStartup(StartupEventArgs e)
            {
                TouchManager.IsEnabled = false;
                base.OnStartup(e);
            }
        }
        // << touchmanager-features-block_1-cs

        private void Block4Wrapper()
        {
            // >> touchmanager-features-block_4-cs
            TouchManager.SetScrollViewerSwipeMode(this.element, ScrollViewerSwipeMode.Parent);
            // << touchmanager-features-block_4-cs
        }

        private void Block7Wrapper()
        {
            // >> touchmanager-features-block_7-cs
            TouchManager.SetDragStartTrigger(this.element, TouchDragStartTrigger.TapHoldAndMove);
            // << touchmanager-features-block_7-cs
        }

    }
}