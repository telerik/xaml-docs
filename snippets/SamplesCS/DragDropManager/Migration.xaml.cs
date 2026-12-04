using Telerik.Windows.Controls;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Collections;
using System.Collections.Generic;
using Telerik.Windows.Controls.DragDrop;
using Telerik.Windows.DragDrop;

namespace WpfApplication.SamplesCS.DragDropManagerCode
{
    public partial class Migration : Window
    {
        public Migration()
        {
            this.InitializeComponent();
        }

        private Grid LayoutRoot = new Grid();

        public class ApplicationInfo
        {
        }

        // >> dragdropmanager-migration-block_1-cs
        private void OnDragQuery(object sender, DragDropQueryEventArgs e)
        {
            ListBoxItem listBoxItem = e.Options.Source as ListBoxItem;
            System.Windows.Controls.ListBox box = ItemsControl.ItemsControlFromItemContainer(listBoxItem) as System.Windows.Controls.ListBox;
            if (e.Options.Status == DragStatus.DragQuery && box != null)
            {
                e.Options.Payload = box.SelectedItem;
                ContentControl cue = new ContentControl();
                cue.ContentTemplate = this.Resources["ApplicationDragTemplate"] as DataTemplate;
                cue.Content = box.SelectedItem;
                e.Options.DragCue = cue;
                e.Options.ArrowCue = RadDragAndDropManager.GenerateArrowCue();
            }
            e.QueryResult = true;
        }
        // << dragdropmanager-migration-block_1-cs

        // >> dragdropmanager-migration-block_2-cs
        private void OnDragInitialize(object sender, DragInitializeEventArgs args)
        {
            args.AllowedEffects = DragDropEffects.All; // Coresponds to the QueryResult

            // Coresponds to the payload setting
            var payload = DragDropPayloadManager.GeneratePayload(null);
            payload.SetData("DragData", ((FrameworkElement)args.OriginalSource).DataContext);
            args.Data = payload;

            // Coresponds to the cue setting (e.Options.DragCue)
            args.DragVisual = new ContentControl { Content = args.Data, ContentTemplate = LayoutRoot.Resources["ApplicationTemplate"] as DataTemplate };
        }
        // << dragdropmanager-migration-block_2-cs

        // >> dragdropmanager-migration-block_3-cs
        private void OnDragInfo(object sender, DragDropEventArgs e)
        {
            ListBoxItem listBoxItem = e.Options.Source as ListBoxItem;
            System.Windows.Controls.ListBox box = ItemsControl.ItemsControlFromItemContainer(listBoxItem) as System.Windows.Controls.ListBox;
            IList<ApplicationInfo> itemsSource = box.ItemsSource as IList<ApplicationInfo>;
            ApplicationInfo payload = e.Options.Payload as ApplicationInfo;
            if (e.Options.Status == DragStatus.DragComplete)
            {
                if (payload != null && itemsSource.Contains(payload))
                {
                    itemsSource.Remove(payload);
                }
            }
        }
        // << dragdropmanager-migration-block_3-cs

        // >> dragdropmanager-migration-block_4-cs
        public void OnDragCompleted(object sender, Telerik.Windows.DragDrop.DragDropCompletedEventArgs args)
        {
            if (args.Effects != DragDropEffects.Scroll && args.Effects != DragDropEffects.Move)
            {
                var sourceControl = sender as System.Windows.Controls.ListBox;
                var sourceItems = sourceControl.ItemsSource as IList;
                var draggedData = DragDropPayloadManager.GetDataFromObject(args.Data, "DragData");

                if (sourceItems != null)
                {
                    sourceItems.Remove(draggedData);
                }
            }
        }
        // << dragdropmanager-migration-block_4-cs

        // >> dragdropmanager-migration-block_5-cs
        private void OnDropInfo(object sender, DragDropEventArgs e)
        {
            ItemsControl box = e.Options.Destination as ItemsControl;
            IList<ApplicationInfo> itemsSource = box.ItemsSource as IList<ApplicationInfo>;
            ApplicationInfo payload = e.Options.Payload as ApplicationInfo;
            if (e.Options.Status == DragStatus.DropComplete)
                if (!itemsSource.Contains(payload))
                    itemsSource.Add(payload);
        }
        // << dragdropmanager-migration-block_5-cs

        // >> dragdropmanager-migration-block_6-cs
        private void OnDrop(object sender, Telerik.Windows.DragDrop.DragEventArgs args)
        {
            var destinationControl = sender as System.Windows.Controls.ListBox;
            var destinationItems = destinationControl.ItemsSource as IList;
            var draggedData = DragDropPayloadManager.GetDataFromObject(args.Data, "DragData");

            if (draggedData != null && args.Effects != DragDropEffects.None)
            {
                destinationItems.Add(draggedData);
            }
        }
        // << dragdropmanager-migration-block_6-cs

        // >> dragdropmanager-migration-block_7-cs
        private void OnDragOver(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            if (!(e.OriginalSource is FrameworkElement))
            {
                e.Effects = DragDropEffects.None;
                e.Handled = true;
            }
        }
        // << dragdropmanager-migration-block_7-cs

        // >> dragdropmanager-migration-block_8-cs
        private void OnGiveFeedback(object sender, Telerik.Windows.DragDrop.GiveFeedbackEventArgs args)
        {
            args.SetCursor(Cursors.Arrow);
            args.Handled = true;
        }
        // << dragdropmanager-migration-block_8-cs
    }
}