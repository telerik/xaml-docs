using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.DragDrop;
using Telerik.Windows.DragDrop.Behaviors;
using Telerik.Windows.Controls.TreeView;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using System.Windows.Controls;
using System.ComponentModel;
using WpfApplication.SamplesCS.TreeView.HowToDragAndDropImplementBetweenTreeviewAndListboxHelpersBlock7;

namespace WpfApplication.SamplesCS.TreeView.HowToDragAndDropImplementBetweenTreeviewAndListboxHelpersBlock7
{
    // >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_7-cs
    using Telerik.Windows.Controls;

    public class DropIndicationDetails : ViewModelBase
    {
        private object currentDraggedItem;
        private DropPosition currentDropPosition;
        private object currentDraggedOverItem;

        public object CurrentDraggedOverItem
        {
            get
            {
                return currentDraggedOverItem;
            }
            set
            {
                if (this.currentDraggedOverItem != value)
                {
                    currentDraggedOverItem = value;
                    OnPropertyChanged("CurrentDraggedOverItem");
                }
            }
        }

        public int DropIndex { get; set; }

        public DropPosition CurrentDropPosition
        {
            get
            {
                return this.currentDropPosition;
            }
            set
            {
                if (this.currentDropPosition != value)
                {
                    this.currentDropPosition = value;
                    OnPropertyChanged("CurrentDropPosition");
                }
            }
        }

        public object CurrentDraggedItem
        {
            get
            {
                return this.currentDraggedItem;
            }
            set
            {
                if (this.currentDraggedItem != value)
                {
                    this.currentDraggedItem = value;
                    OnPropertyChanged("CurrentDraggedItem");
                }
            }
        }
    }
    // << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_7-cs
}

namespace WpfApplication.SamplesCS.TreeView.HowToDragAndDropImplementBetweenTreeviewAndListboxHelpers
{
    // >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_3-cs
    using Telerik.Windows.DragDrop;
    using Telerik.Windows.Controls;
    using Telerik.Windows.DragDrop.Behaviors;
    using Telerik.Windows.Controls.TreeView;

    public class ListBoxDragDropBehavior
    {
        private System.Windows.Controls.ListBox _associatedObject;
        /// <summary>
        /// object that will be associated with the ListBox instance that enables the behavior
        /// </summary>
        public System.Windows.Controls.ListBox AssociatedObject
        {
            get
            {
                return _associatedObject;
            }
            set
            {
                _associatedObject = value;
            }
        }

        private static Dictionary<System.Windows.Controls.ListBox, ListBoxDragDropBehavior> instances;

        static ListBoxDragDropBehavior()
        {
            instances = new Dictionary<System.Windows.Controls.ListBox, ListBoxDragDropBehavior>();
        }

        public static bool GetIsEnabled(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsEnabledProperty);
        }

        public static void SetIsEnabled(DependencyObject obj, bool value)
        {
            ListBoxDragDropBehavior behavior = GetAttachedBehavior(obj as System.Windows.Controls.ListBox);

            behavior.AssociatedObject = obj as System.Windows.Controls.ListBox;

            if (value)
            {
                behavior.Initialize();
            }
            else
            {
                behavior.CleanUp();
            }
            obj.SetValue(IsEnabledProperty, value);
        }

        // Using a DependencyProperty as the backing store for IsEnabled state of the behavior
        public static readonly DependencyProperty IsEnabledProperty =
            DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(ListBoxDragDropBehavior),
                new PropertyMetadata(new PropertyChangedCallback(OnIsEnabledPropertyChanged)));

        public static void OnIsEnabledPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            SetIsEnabled(dependencyObject, (bool)e.NewValue);
        }

        private static ListBoxDragDropBehavior GetAttachedBehavior(System.Windows.Controls.ListBox listBox)
        {
            if (!instances.ContainsKey(listBox))
            {
                instances[listBox] = new ListBoxDragDropBehavior();
                instances[listBox].AssociatedObject = listBox;
            }

            return instances[listBox];
        }

        //initializes the behavior by detaching from any existing DragDropManager event handlers and attaching new DragDropManager event handlers
        protected virtual void Initialize()
        {
            this.UnsubscribeFromDragDropEvents();
            this.SubscribeToDragDropEvents();
        }

        //cleans up after disabling the behavior by detaching from the DragDropManager event handlers
        protected virtual void CleanUp()
        {
            this.UnsubscribeFromDragDropEvents();
        }

        //attaching new DragDropManager event handlers
        private void SubscribeToDragDropEvents()
        {

        }

        //unsubscribing from the DragDropManager event handlers
        private void UnsubscribeFromDragDropEvents()
        {

        }
    }
    // << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_3-cs

    public class ListBoxDragDropBehaviorFull
    {
        public System.Windows.Controls.ListBox AssociatedObject { get; set; }

        // >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_5-cs
        //attaching new DragDropManager event handlers
        private void SubscribeToDragDropEvents2()
        {
            DragDropManager.AddDragInitializeHandler(this.AssociatedObject, OnDragInitialize2);
            DragDropManager.AddGiveFeedbackHandler(this.AssociatedObject, OnGiveFeedback2);
            DragDropManager.AddDropHandler(this.AssociatedObject, OnDrop2);
            DragDropManager.AddDragDropCompletedHandler(this.AssociatedObject, OnDragDropCompleted2);
            DragDropManager.AddDragOverHandler(this.AssociatedObject, OnDragOver2);
        }

        //unsubscribing from the DragDropManager event handlers
        private void UnsubscribeFromDragDropEvents2()
        {
            DragDropManager.RemoveDragInitializeHandler(this.AssociatedObject, OnDragInitialize2);
            DragDropManager.RemoveGiveFeedbackHandler(this.AssociatedObject, OnGiveFeedback2);
            DragDropManager.RemoveDropHandler(this.AssociatedObject, OnDrop2);
            DragDropManager.RemoveDragDropCompletedHandler(this.AssociatedObject, OnDragDropCompleted2);
            DragDropManager.RemoveDragOverHandler(this.AssociatedObject, OnDragOver2);

        }
        private void OnDragInitialize2(object sender, DragInitializeEventArgs e)
        {
        }

        private void OnGiveFeedback2(object sender, Telerik.Windows.DragDrop.GiveFeedbackEventArgs e)
        {
        }

        private void OnDragDropCompleted2(object sender, DragDropCompletedEventArgs e)
        {
        }

        private void OnDrop2(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
        }

        private void OnDragOver2(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
        }
        // << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_5-cs
    }

    public class ListBoxDragDropBehaviorHandlers1
    {
        public System.Windows.Controls.ListBox AssociatedObject { get; set; }

        // >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_9-cs
        private void OnDragInitialize(object sender, DragInitializeEventArgs e)
        {
            DropIndicationDetails details = new DropIndicationDetails();
            var listBoxItem = e.OriginalSource as System.Windows.Controls.ListBoxItem ?? (e.OriginalSource as FrameworkElement).ParentOfType<System.Windows.Controls.ListBoxItem>();

            var item = listBoxItem != null ? listBoxItem.DataContext : (sender as System.Windows.Controls.ListBox).SelectedItem;
            details.CurrentDraggedItem = item;

            IDragPayload dragPayload = DragDropPayloadManager.GeneratePayload(null);

            dragPayload.SetData("DraggedData", item);
            dragPayload.SetData("DropDetails", details);

            e.Data = dragPayload;

            e.DragVisual = new Telerik.Windows.Controls.DragVisual()
            {
                Content = details,
                ContentTemplate = this.AssociatedObject.Resources["DraggedItemTemplate"] as DataTemplate
            };
            e.DragVisualOffset = e.RelativeStartPoint;
            e.AllowedEffects = DragDropEffects.All;
            e.Handled = true;
        }
        // << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_9-cs
    }

    public class ListBoxDragDropBehaviorHandlers2
    {
        // >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_11-cs
        private void OnGiveFeedback(object sender, Telerik.Windows.DragDrop.GiveFeedbackEventArgs e)
        {
            e.SetCursor(Cursors.Arrow);
            e.Handled = true;
        }
        // << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_11-cs
    }

    public class ListBoxDragDropBehaviorHandlers3
    {
        public System.Windows.Controls.ListBox AssociatedObject { get; set; }

        // >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_13-cs
        private void OnDragOver(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            TreeViewDragDropOptions options = DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key) as TreeViewDragDropOptions;
            if (options == null)
            {
                e.Effects = DragDropEffects.None;
                e.Handled = true;
                return;
            }
            var draggedItem = options.DraggedItems.FirstOrDefault();
            var itemsType = (this.AssociatedObject.ItemsSource as IList).AsQueryable().ElementType;


            if (draggedItem.GetType() != itemsType)
            {
                e.Effects = DragDropEffects.None;
            }
            else
            {
                (options.DragVisual as TreeViewDragVisual).IsDropPossible = true;
                options.DropAction = DropAction.Move;
                options.UpdateDragVisual();
            }
            e.Handled = true;
        }
        // << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_13-cs
    }

    public class ListBoxDragDropBehaviorHandlers4
    {
        // >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_15-cs
        private void OnDrop(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            TreeViewDragDropOptions options = DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key) as TreeViewDragDropOptions;
            if (options == null) return;
            var draggedItem = options.DraggedItems.FirstOrDefault();

            if (draggedItem == null)
            {
                return;
            }

            if (e.Effects != DragDropEffects.None)
            {
                var collection = (sender as System.Windows.Controls.ListBox).ItemsSource as IList;
                collection.Add(draggedItem);
            }

            e.Handled = true;
        }

        private void OnDragDropCompleted(object sender, DragDropCompletedEventArgs e)
        {
            var draggedItem = DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedData");

            if (e.Effects != DragDropEffects.None)
            {
                var collection = (sender as System.Windows.Controls.ListBox).ItemsSource as IList;
                collection.Remove(draggedItem);
            }
        }
        // << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_15-cs
    }
}

namespace WpfApplication.SamplesCS.TreeView
{
    using WpfApplication.SamplesCS.TreeView.HowToDragAndDropImplementBetweenTreeviewAndListboxHelpers;

    public partial class HowToDragAndDropImplementBetweenTreeviewAndListbox : Window
    {
        public HowToDragAndDropImplementBetweenTreeviewAndListbox()
        {
            this.InitializeComponent();
        }

        private void WireUpDropHandler()
        {
            // >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_17-cs
            DragDropManager.AddDropHandler(allProductsView, OnDrop);
            // << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_17-cs
        }

        // >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_19-cs
        IList destinationItems = null;
        private void OnDrop(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            var data = DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedData");
            if (data == null) return;
            if (e.Effects != DragDropEffects.None)
            {
                var destinationItem = (e.OriginalSource as FrameworkElement).ParentOfType<RadTreeViewItem>();
                var dropDetails = DragDropPayloadManager.GetDataFromObject(e.Data, "DropDetails") as DropIndicationDetails;

                if (destinationItems != null)
                {
                    int dropIndex = dropDetails.DropIndex >= destinationItems.Count ? destinationItems.Count : dropDetails.DropIndex < 0 ? 0 : dropDetails.DropIndex;
                    this.destinationItems.Insert(dropIndex, data);
                }
            }
        }
        // << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_19-cs

        // >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_21-cs
        private void OnItemDragOver(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            var item = (e.OriginalSource as FrameworkElement).ParentOfType<RadTreeViewItem>();
            if (item == null)
            {
                e.Effects = DragDropEffects.None;
                e.Handled = true;
                return;
            }
            var position = GetPosition(item, e.GetPosition(item));
            if (item.Level == 0 && position != DropPosition.Inside)
            {
                e.Effects = DragDropEffects.None;
                e.Handled = true;
                return;
            }
            RadTreeView tree = sender as RadTreeView;
            var draggedData = DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedData");
            var dropDetails = DragDropPayloadManager.GetDataFromObject(e.Data, "DropDetails") as DropIndicationDetails;

            if ((draggedData == null && dropDetails == null))
            {
                return;
            }
            if (position != DropPosition.Inside)
            {
                e.Effects = DragDropEffects.All;

                destinationItems = item.Level > 0 ? (IList)item.ParentItem.ItemsSource : (IList)tree.ItemsSource;
                int index = destinationItems.IndexOf(item.Item);
                dropDetails.DropIndex = position == DropPosition.Before ? index : index + 1;
            }
            else
            {
                destinationItems = (IList)item.ItemsSource;
                int index = 0;

                if (destinationItems == null)
                {
                    e.Effects = DragDropEffects.None;
                }
                else
                {
                    e.Effects = DragDropEffects.All;
                    dropDetails.DropIndex = index;
                }
            }

            dropDetails.CurrentDraggedOverItem = item.Item;
            dropDetails.CurrentDropPosition = position;

            e.Handled = true;
        }

        private DropPosition GetPosition(RadTreeViewItem item, Point point)
        {
            double treeViewItemHeight = 24;
            if (point.Y < treeViewItemHeight / 4)
            {
                return DropPosition.Before;
            }
            else if (point.Y > treeViewItemHeight * 3 / 4)
            {
                return DropPosition.After;
            }

            return DropPosition.Inside;
        }
        // << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_21-cs

    }
}