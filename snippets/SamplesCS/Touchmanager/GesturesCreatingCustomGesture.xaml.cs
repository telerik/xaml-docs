using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using Telerik.Windows;
using Telerik.Windows.Input.Touch;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.Touchmanager
{
    public partial class GesturesCreatingCustomGesture : Window
    {
        public GesturesCreatingCustomGesture()
        {
            this.InitializeComponent();
        }

        public class TwoFingerTapGestureRecognizerStub
        {
            // >> touchmanager-gestures-creating-custom-gesture-block_1-cs
            public class TwoFingerTapGestureRecognizer : GestureRecognizerBase
            {
                public TwoFingerTapGestureRecognizer(UIElement element)
                    : base(element)
                {
                }

                public override void OnTouchEnter(GestureRecognizerEventArgs args)
                {
                }

                public override void OnTouchDown(GestureRecognizerEventArgs args)
                {
                    // code here
                }

                public override void OnTouchMove(GestureRecognizerEventArgs args)
                {
                }

                public override void OnTouchUp(GestureRecognizerEventArgs args)
                {
                    // code here
                }

                public override void OnTouchLeave(GestureRecognizerEventArgs args)
                {
                    // code here
                }
            }
            // << touchmanager-gestures-creating-custom-gesture-block_1-cs
        }

        public class TwoFingerTapGestureRecognizer : GestureRecognizerBase
        {
            public TwoFingerTapGestureRecognizer(UIElement element)
                : base(element)
            {
            }

            public bool HasGestureHandlers { get; set; }

            public override void OnTouchEnter(GestureRecognizerEventArgs args)
            {
            }

            public override void OnTouchMove(GestureRecognizerEventArgs args)
            {
            }

            // >> touchmanager-gestures-creating-custom-gesture-block_3-cs
            private static readonly TimeSpan AllowedInterval = TimeSpan.FromMilliseconds(300);
            private static readonly int MaxTouchCount = 2;
            private DateTime originTouchTime;
            private bool isTwoFingerGesture;
            private List<int> touchIds = new List<int>();
            private List<WeakReference> handlers = new List<WeakReference>();
            // << touchmanager-gestures-creating-custom-gesture-block_3-cs

            // >> touchmanager-gestures-creating-custom-gesture-block_5-cs
            public override void OnTouchDown(GestureRecognizerEventArgs args)
            {
                this.touchIds.Add(args.TouchId);
                if (this.touchIds.Count == 1)
                {
                    this.originTouchTime = DateTime.Now;
                }
                this.isTwoFingerGesture = this.touchIds.Count == MaxTouchCount;
            }
            // << touchmanager-gestures-creating-custom-gesture-block_5-cs

            // >> touchmanager-gestures-creating-custom-gesture-block_7-cs
            public override void OnTouchLeave(GestureRecognizerEventArgs args)
            {
                this.touchIds.Remove(args.TouchId);
            }
            // << touchmanager-gestures-creating-custom-gesture-block_7-cs

            // >> touchmanager-gestures-creating-custom-gesture-block_9-cs
            public override void OnTouchUp(GestureRecognizerEventArgs args)
            {
                this.touchIds.Remove(args.TouchId);
                if (this.touchIds.Count == 0 && this.isTwoFingerGesture)
                {
                    var ellapsed = DateTime.Now - this.originTouchTime;
                    if (ellapsed <= TwoFingerTapGestureRecognizer.AllowedInterval &&
                        GestureManager.CanActivateGesture(this.Element, "TwoFingerTapGesture"))
                    {
                        var token = GestureManager.ActivateGesture(this.Element, "TwoFingerTapGesture", null);
                        GestureExtensions.RaiseTwoFingerTap(this.Element);
                        token.DeactivateGesture();
                    }
                }
            }
            // << touchmanager-gestures-creating-custom-gesture-block_9-cs

            // >> touchmanager-gestures-creating-custom-gesture-block_11-cs
            public void AddHandler(RoutedEventHandler handler)
            {
                this.handlers.Add(new WeakReference(handler));
                this.HasGestureHandlers = true;
            }

            public void RemoveHandler(RoutedEventHandler handler)
            {
                for (int i = this.handlers.Count - 1; i >= 0; i--)
                {
                    var target = this.handlers[i].Target as RoutedEventHandler;
                    if (handler == target || target == null)
                    {
                        this.handlers.RemoveAt(i);
                    }
                }
                this.HasGestureHandlers = this.handlers.Count > 0;
            }
            // << touchmanager-gestures-creating-custom-gesture-block_11-cs
        }

        // >> touchmanager-gestures-creating-custom-gesture-block_13-cs
        public class TwoFingerTapGestureRecognizerFactory : IGestureRecognizerFactory
        {
            public GestureRecognizerBase CreateGestureRecognizer(System.Windows.UIElement element)
            {
                return new TwoFingerTapGestureRecognizer(element);
            }

            public int Priority
            {
                get { return 0; }
            }

            public void RegisterGestureTransitions()
            {
            }
        }
        // << touchmanager-gestures-creating-custom-gesture-block_13-cs

        public class Block16Container
        {
            private static readonly RoutedEvent TwoFingerTapEvent = EventManager.RegisterRoutedEvent(
                "TwoFingerTap",
                RoutingStrategy.Direct,
                typeof(RoutedEventHandler),
                typeof(TouchManager));

            private UIElement uiElement;
            private RoutedEventHandler handler;
            private UIElement element;

            private void Block16Wrapper()
            {
                // >> touchmanager-gestures-creating-custom-gesture-block_16-cs
                GestureManager.RegisterGestureRecognizerFactory(new TwoFingerTapGestureRecognizerFactory());
                //-----------
                TwoFingerTapGestureRecognizer recognizer = GestureManager.GetOrCreateGestureRecognizer<TwoFingerTapGestureRecognizer>(uiElement);
                recognizer.AddHandler(handler);
                element.AddHandler(TwoFingerTapEvent, handler, false);
                // << touchmanager-gestures-creating-custom-gesture-block_16-cs
            }
        }

        // >> touchmanager-gestures-creating-custom-gesture-block_18-cs
        public class GestureExtensions
        {
            private static readonly RoutedEvent TwoFingerTapEvent = EventManager.RegisterRoutedEvent(
                "TwoFingerTap",
                RoutingStrategy.Direct,
                typeof(RoutedEventHandler),
                typeof(TouchManager));

            public static void AddTwoFingerTapEventHandler(UIElement element, RoutedEventHandler handler)
            {
                TwoFingerTapGestureRecognizer recognizer = GestureManager.GetOrCreateGestureRecognizer<TwoFingerTapGestureRecognizer>(element);
                recognizer.AddHandler(handler);
                element.AddHandler(TwoFingerTapEvent, handler, false);
            }

            internal static void RaiseTwoFingerTap(UIElement element)
            {
                element.RaiseEvent(new RoutedEventArgs(TwoFingerTapEvent, element));
            }
        }
        // << touchmanager-gestures-creating-custom-gesture-block_18-cs

        public partial class Example : UserControl
        {
            private UIElement element;

            private void InitializeComponent() { }
        }

        // >> touchmanager-gestures-creating-custom-gesture-block_20-cs
        public partial class Example : UserControl
        {
            static Example()
            {
                GestureManager.RegisterGestureRecognizerFactory(new TwoFingerTapGestureRecognizerFactory());
            }

            public Example()
            {
                InitializeComponent();
                GestureExtensions.AddTwoFingerTapEventHandler(this.element, this.OnElementTwoFingerTap);
            }

            private void OnElementTwoFingerTap(object sender, RoutedEventArgs e)
            {
                this.element.Opacity = this.element.Opacity == 1 ? 0.5 : 1;
            }
        }
        // << touchmanager-gestures-creating-custom-gesture-block_20-cs

    }
}