using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Scheduling;
using Telerik.Windows.Controls.GanttView;
using System;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class FeaturesDragAndDropDragdropCustomBehaviors : Window
    {
        public FeaturesDragAndDropDragdropCustomBehaviors()
        {
            this.InitializeComponent();
        }
    }

    // >> radganttview-features-drag-and-drop-dragdrop-custom-behaviors-block_1-cs
    public class CustomDragDropBehavior : Telerik.Windows.Controls.GanttView.GanttDragDropBehavior
    {
        protected override bool CanStartDrag(SchedulingDragDropState state)
        {
            var task = state.DraggedItem as GanttTask;
            if (task.IsMilestone)
                return false;

            return base.CanStartDrag(state);
        }
    }
    // << radganttview-features-drag-and-drop-dragdrop-custom-behaviors-block_1-cs

    // >> radganttview-features-drag-and-drop-dragdrop-custom-behaviors-block_3-cs
    public class SnappingSchedulingResizeBehavior : SchedulingResizeBehavior
    {
        protected override void Resize(SchedulingResizeState state)
        {
            if (state.IsResizeFromEnd)
            {
                state.DestinationSlot.End = RoundUpDateTime(state.DestinationSlot.End);
            }
            else
            {
                state.DestinationSlot.Start = RoundUpDateTime(state.DestinationSlot.Start);
            }

            base.Resize(state);
        }

        private DateTime RoundUpDateTime(DateTime dateTime)
        {
            DateTime result;
            if (dateTime.Hour >= 12)
            {
                result = RoundUpToNextDay(dateTime);
            }
            else
            {
                result = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day);
            }

            return result;
        }

        private static DateTime RoundUpToNextDay(DateTime dateTime)
        {
            DateTime result;
            if (dateTime.Day == DateTime.DaysInMonth(dateTime.Year, dateTime.Month))
            {
                if (dateTime.Month < 12)
                {
                    result = new DateTime(dateTime.Year, dateTime.Month + 1, 1);
                }
                else
                {
                    result = new DateTime(dateTime.Year + 1, 1, 1);
                }
            }
            else
            {
                result = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day + 1);
            }
            return result;
        }
    }
    // << radganttview-features-drag-and-drop-dragdrop-custom-behaviors-block_3-cs
}