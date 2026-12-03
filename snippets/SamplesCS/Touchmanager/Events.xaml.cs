using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Input.Touch;

namespace WpfApplication.SamplesCS.Touchmanager
{
    public partial class Events : Window
    {
        UIElement uiElement = new UIElement();
        // >> touchmanager-events-block_1-cs
        public Events()
        {
            this.InitializeComponent();
            TouchManager.AddTapEventHandler(uiElement, new TapEventHandler(OnUIElementTap));
            TouchManager.AddTouchDownEventHandler(uiElement, new TouchEventHandler(OnUIElementTouchDown));
        }
        private void OnUIElementTap(object sender, TapEventArgs args)
        {
        }

        private void OnUIElementTouchDown(object sender, TouchEventArgs args)
        {
        }
        // << touchmanager-events-block_1-cs

    }
}