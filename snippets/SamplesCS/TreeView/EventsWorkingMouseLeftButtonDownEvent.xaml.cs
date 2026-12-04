using System.Windows;
using System.Windows.Input;
using Telerik.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class EventsWorkingMouseLeftButtonDownEvent : Window
    {
        public EventsWorkingMouseLeftButtonDownEvent()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-events-working-mouse-left-button-down-event-block_2-cs
        void AddEventHandler()
        {
            this.radTreeView.AddHandler(RadTreeViewItem.MouseLeftButtonDownEvent, new MouseButtonEventHandler(this.radTreeView_MouseLeftButtonDown), true);
        }
        private void radTreeView_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Telerik.Windows.Controls.RadTreeView treeView = sender as Telerik.Windows.Controls.RadTreeView;
        }
        // << radtreeview-events-working-mouse-left-button-down-event-block_2-cs
    }
}