using System;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;
using static WpfApplication.SamplesCS.ScheduleView.FeaturesCustomizingDialogWindows;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesCustomizingDialogWindows : Window
    {
        public FeaturesCustomizingDialogWindows()
        {
            this.InitializeComponent();
        }
        class WrapperClass2
        {
            // >> radscheduleview-features-customizing-dialog-windows-block_1-cs
            public class CustomScheduleViewDialogHostFactory : ScheduleViewDialogHostFactory
            {
                protected override IScheduleViewDialogHost CreateNew(ScheduleViewBase scheduleView, DialogType dialogType)
                {
                    var host = base.CreateNew(scheduleView, dialogType);
                    var window = host as RadWindow;
                    // Set properties on RadWindow here.
                    return host;
                }
            }
            // << radscheduleview-features-customizing-dialog-windows-block_1-cs
        }



        // >> radscheduleview-features-customizing-dialog-windows-block_3-cs
        public class WindowDialogHost : Window, IScheduleViewDialogHost
        {
            public new event EventHandler<WindowClosedEventArgs> Closed;
            public ScheduleViewBase ScheduleView
            {
                get;
                set;
            }
            protected override void OnClosed(System.EventArgs e)
            {
                base.OnClosed(e);
                if (this.Closed != null)
                {
                    this.Closed(this, new WindowClosedEventArgs());
                }
            }
            public void Show(bool isModal)
            {
                if (this.Owner == null && this.ScheduleView != null)
                {
                    this.Owner = this.ScheduleView.ParentOfType<Window>();
                }
                if (isModal)
                {
                    this.ShowDialog();
                }
                else
                {
                    this.Show();
                }
            }
        }
        // << radscheduleview-features-customizing-dialog-windows-block_3-cs

        class Wrapper333
        {
            public class ChildWindow
            {
                protected virtual void OnOpened() { }
                protected virtual void OnClosed(System.EventArgs e) { }
                protected void Close() { }
                protected void Show() { }
            }

            // >> radscheduleview-features-customizing-dialog-windows-block_4-cs
            public class WindowDialogHost : ChildWindow, IScheduleViewDialogHost
            {
                private bool opened;

                protected override void OnOpened()
                {
                    base.OnOpened();
                    this.opened = true;
                }
                protected override void OnClosed(System.EventArgs e)
                {
                    base.OnClosed(e);
                    if (this.Closed != null && this.opened)
                    {
                        this.opened = false;
                        this.Closed(this, new WindowClosedEventArgs());
                    }
                }

                public new event EventHandler<WindowClosedEventArgs> Closed;

                public ScheduleViewBase ScheduleView { get; set; }
                public object DataContext { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
                public Style Style { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
                public object Content { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

                void IScheduleViewDialogHost.Close()
                {
                    if (this.opened)
                    {
                        this.Close();
                    }
                }

                public void Show(bool isModal)
                {
                    this.Show();
                }
            }
            // << radscheduleview-features-customizing-dialog-windows-block_4-cs
        }




        // >> radscheduleview-features-customizing-dialog-windows-block_6-cs
        public class CustomScheduleViewDialogHostFactory : IScheduleViewDialogHostFactory
        {
            public virtual IScheduleViewDialogHost CreateNew(ScheduleViewBase scheduleView, DialogType dialogType)
            {
                var window = new WindowDialogHost
                {
                    Content = new SchedulerDialog(),
                    ScheduleView = scheduleView
                    // Set additional properties here
                };
                return window;
            }
        }
        // << radscheduleview-features-customizing-dialog-windows-block_6-cs

    }
    // >> radscheduleview-features-customizing-dialog-windows-block_5-cs
    public class CustomScheduleViewDialogHostFactory : ScheduleViewDialogHostFactory
    {
        protected override IScheduleViewDialogHost CreateNew(ScheduleViewBase scheduleView, DialogType dialogType)
        {
            var window = new WindowDialogHost
            {
                Content = new SchedulerDialog(),
                ScheduleView = scheduleView,
                Width = 580,
                Height = 350,
                Background = new SolidColorBrush(Colors.LightSkyBlue)
                // Set additional properties here
            };
            return window;
        }
    }
    // << radscheduleview-features-customizing-dialog-windows-block_5-cs
}