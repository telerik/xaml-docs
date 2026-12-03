using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Input.Touch;

namespace WpfApplication.SamplesCS.Touchmanager
{
    public partial class GesturesCustomGestures : Window
    {
        public GesturesCustomGestures()
        {
            this.InitializeComponent();
        }

        // >> touchmanager-gestures-custom-gestures-block_1-cs
        public class MyGestureRecognizer : GestureRecognizerBase
        {
            public MyGestureRecognizer(UIElement element)
                : base(element)
            {
            }

            public override void OnTouchEnter(GestureRecognizerEventArgs args)
            {
            }

            public override void OnTouchDown(GestureRecognizerEventArgs args)
            {
            }

            public override void OnTouchMove(GestureRecognizerEventArgs args)
            {
            }

            public override void OnTouchUp(GestureRecognizerEventArgs args)
            {
            }

            public override void OnTouchLeave(GestureRecognizerEventArgs args)
            {
            }
        }
        // << touchmanager-gestures-custom-gestures-block_1-cs

        // >> touchmanager-gestures-custom-gestures-block_3-cs
        public class MyGestureRecognizerFactory : IGestureRecognizerFactory
        {
            public GestureRecognizerBase CreateGestureRecognizer(System.Windows.UIElement element)
            {
                return new MyGestureRecognizer(element);
            }

            public int Priority
            {
                get
                {
                    return 0;
                }
            }

            public void RegisterGestureTransitions()
            {
            }
        }
        // << touchmanager-gestures-custom-gestures-block_3-cs

    }
}