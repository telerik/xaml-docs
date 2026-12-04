using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.DragDrop;
using System.Windows.Controls;
using System.Windows.Input;
using DragEventArgs = Telerik.Windows.DragDrop.DragEventArgs;

namespace WpfApplication.SamplesCS.DragDropManagerCode
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        private object myDragPayload = new object();
    }
}

namespace WpfApplication.SamplesCS.DragDropManagerCode.EventsBlock1
{
    using Telerik.Windows.Controls;
    using System.Windows;
    using Telerik.Windows.DragDrop;
    using Windows = Telerik.Windows;

    public partial class MainWindow : Window
    {
        private DependencyObject source = new DependencyObject();
        private FrameworkElement frameworkElement = new FrameworkElement();

        private void InitializeComponent()
        {
        }

        // >> dragdropmanager-events-block_1-cs

        public MainWindow()
        {
            InitializeComponent();

            DragDropManager.AddDragInitializeHandler(source, new Windows.DragDrop.DragInitializeEventHandler(OnDragInitialized));
            DragDropManager.AddDragDropCompletedHandler(source, new DragDropCompletedEventHandler(OnDragDropCompleted));
            DragDropManager.AddGiveFeedbackHandler(source, new Windows.DragDrop.GiveFeedbackEventHandler(OnGiveFeedBack));
            DragDropManager.AddQueryContinueDragHandler(source, new Windows.DragDrop.QueryContinueDragEventHandler(OnQueryContinue));
            DragDropManager.AddDragOverHandler(frameworkElement, OnElementDragOver);
            DragDropManager.AddDragLeaveHandler(frameworkElement, OnElementDragLeave);
            DragDropManager.AddDropHandler(frameworkElement, OnElementDrop);

            // to unsubscribe from an event, use the remove methods of DragDropManager
            // e.g.: 
            // DragDropManager.RemoveDragInitializeHandler(frameworkElement, OnDragInitialized);
            // DragDropManager.RemoveDragLeaveHandler(frameworkElement, OnElementDragLeave);
        }

        private void OnDragInitialized(object sender, DragInitializeEventArgs e)
        {
        }

        private void OnDragDropCompleted(object sender, DragDropCompletedEventArgs e)
        {
        }

        private void OnGiveFeedBack(object sender, Telerik.Windows.DragDrop.GiveFeedbackEventArgs args)
        {
        }

        private void OnQueryContinue(object sender, Telerik.Windows.DragDrop.QueryContinueDragEventArgs args)
        {
        }

        private void OnElementDragOver(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
        }

        private void OnElementDragLeave(object sender, Telerik.Windows.DragDrop.DragEventArgs args)
        {
        }

        private void OnElementDrop(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
        }
        // << dragdropmanager-events-block_1-cs
    }
}

namespace WpfApplication.SamplesCS.DragDropManagerCode
{
    public partial class Events
    {
        private dynamic e;

        // >> dragdropmanager-events-block_3-cs
        private void OnDragInitialized(object sender, DragInitializeEventArgs e)
        {
            // sets the allowed effects of the drag/drop operation
            e.AllowedEffects = DragDropEffects.All;

            // sets the drag visual/cue shown during the drag/drop action
            e.DragVisual = new TextBlock() { Text = "Dragging..." };

            // sets the dragged data
            e.Data = myDragPayload;

            // sets the offset of the DragVisual from the mouse position
            e.DragVisualOffset = new Point(10, 10);

            // set e.Cancel if the drag operation shouldn't start
            //e.Cancel = true;
        }
        // << dragdropmanager-events-block_3-cs

        // >> dragdropmanager-events-block_4-cs
        private void OnGiveFeedBack(object sender, Telerik.Windows.DragDrop.GiveFeedbackEventArgs args)
        {
            DragDropEffects effects = e.Effects;

            // set this to false in order to hide the default cursor shown during the drag/drop operation
            e.UseDefaultCursors = false;

            // use this method to set a custom cursor
            e.SetCursor(Cursors.Wait);
        }
        // << dragdropmanager-events-block_4-cs

        // >> dragdropmanager-events-block_5-cs
        private void OnQueryContinue(object sender, Telerik.Windows.DragDrop.QueryContinueDragEventArgs args)
        {
            bool isEscapePressed = e.EscapePressed;

            // gets or sets the status of the drag operation
            e.Action = DragAction.Continue;

            // holds information about the state of the modifier keys on the keyboard and the mouse buttons
            DragDropKeyStates keyStates = e.KeyStates;
        }
        // << dragdropmanager-events-block_5-cs

        // >> dragdropmanager-events-block_6-cs
        private void OnPreviewGiveFeedBack(object sender, Telerik.Windows.DragDrop.GiveFeedbackEventArgs args)
        {
            DragDropEffects effects = e.Effects;

            // set this to false in order to hide the default cursor shown during the drag/drop operation
            e.UseDefaultCursors = false;

            // use this method to set a custom cursor
            e.SetCursor(Cursors.Wait);
        }
        // << dragdropmanager-events-block_6-cs

        // >> dragdropmanager-events-block_7-cs
        private void OnPreviewQueryContinue(object sender, Telerik.Windows.DragDrop.QueryContinueDragEventArgs args)
        {
            bool isEscapePressed = e.EscapePressed;

            // gets or sets the status of the drag operation
            e.Action = DragAction.Continue;

            // holds information about the state of the modifier keys on the keyboard and the mouse buttons
            DragDropKeyStates keyStates = e.KeyStates;
        }
        // << dragdropmanager-events-block_7-cs

        // >> dragdropmanager-events-block_8-cs
        private void OnDragDropCompleted(object sender, DragDropCompletedEventArgs e)
        {
            DragDropEffects effects = e.Effects;
            object draggedData = e.Data;
        }
        // << dragdropmanager-events-block_8-cs

        // >> dragdropmanager-events-block_9-cs
        private void OnDragOver(object sender, DragEventArgs e)
        {
            // gets the effects allowed by the originator of the drag/drop operation in DragInitialize
            DragDropEffects allowedEffects = e.AllowedEffects;

            // sets the drag/drop effects for the hovered element
            e.Effects = DragDropEffects.All;

            // gets the dragged data object
            object draggedData = e.Data;
        }
        // << dragdropmanager-events-block_9-cs

    }
}