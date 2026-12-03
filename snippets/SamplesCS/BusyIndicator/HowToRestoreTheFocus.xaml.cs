using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.BusyIndicator
{
    public partial class HowToRestoreTheFocus : Window
    {
        public HowToRestoreTheFocus()
        {
            this.InitializeComponent();
        }

        // >> radbusyindicator-how-to-restore-the-focus-declaring_the_attachedproperty-cs
        public class FocusHelper
        {
            private static void OnEnsureFocusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
            {
                if (!(bool)e.NewValue)
                {
                    var control = d as Control;
                    control.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            control.Focus();
                        }));
                }
            }

            public static bool GetEnsureFocus(DependencyObject obj)
            {
                return (bool)obj.GetValue(EnsureFocusProperty);
            }

            public static void SetEnsureFocus(DependencyObject obj, bool value)
            {
                obj.SetValue(EnsureFocusProperty, value);
            }

            public static readonly DependencyProperty EnsureFocusProperty =
                DependencyProperty.RegisterAttached(
                "EnsureFocus",
                typeof(bool),
                typeof(FocusHelper),
                new PropertyMetadata(OnEnsureFocusChanged));
        }
        // << radbusyindicator-how-to-restore-the-focus-declaring_the_attachedproperty-cs

        // >> radbusyindicator-how-to-restore-the-focus-define_the_new_behavior_inside_the_content-cs
        private Control focusedElement { get; set; }
        // << radbusyindicator-how-to-restore-the-focus-define_the_new_behavior_inside_the_content-cs

        // >> radbusyindicator-how-to-restore-the-focus-define_the_new_behavior_inside_the_content-cs
        private DispatcherTimer dispatcherTimer { get; set; }

        public void Example()
        {
            this.dispatcherTimer = new DispatcherTimer();
            dispatcherTimer.Interval = new TimeSpan(0, 0, 5);
            dispatcherTimer.Tick += new EventHandler(timerTick);
            dispatcherTimer.Start();
        }
        private void timerTick(object sender, EventArgs e)
        {
            var isBusy = this.BusyIndicator.IsBusy;
            if (!isBusy)
            {
                this.focusedElement = FocusManagerHelper.GetFocusedElement(this.StackPanel) as Control;
                this.BusyIndicator.IsBusy = true;
            }
            else
            {
                this.BusyIndicator.IsBusy = false;
                if (this.focusedElement != null)
                {
                    this.focusedElement.IsEnabledChanged += focusedElement_IsEnabledChanged;
                }
            }
        }

        private void focusedElement_IsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            this.focusedElement.Focus();
            this.focusedElement.IsEnabledChanged -= focusedElement_IsEnabledChanged;
        }
        // << radbusyindicator-how-to-restore-the-focus-define_the_new_behavior_inside_the_content-cs
    }
}