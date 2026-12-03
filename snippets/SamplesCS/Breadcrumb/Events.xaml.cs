using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Breadcrumb
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radbreadcrumb-events-currentitemchanged_event_handler-cs
        private void RadBreadcrumb_CurrentItemChanged(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            var breadcrumb = (RadBreadcrumb)sender;
            object currentItem = breadcrumb.CurrentItem;
        }
        // << radbreadcrumb-events-currentitemchanged_event_handler-cs
    }
}