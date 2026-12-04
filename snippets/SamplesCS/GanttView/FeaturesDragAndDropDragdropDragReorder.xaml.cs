using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GanttView;
using Telerik.Windows.Controls.Scheduling;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class FeaturesDragAndDropDragdropDragReorder : Window
    {
        public FeaturesDragAndDropDragdropDragReorder()
        {
            this.InitializeComponent();
        }
    }

    namespace FeaturesDragAndDropDragdropDragReorderNS
    {
        // >> radganttview-features-drag-and-drop-dragdrop-drag-reorder-block_1-cs
        public class CustomGanttTask : GanttTask
        {
            private bool isDragReorderAllowed;

            public bool IsDragReorderAllowed
            {
                get
                {
                    return this.isDragReorderAllowed;
                }

                set
                {
                    if (this.isDragReorderAllowed != value)
                    {
                        this.isDragReorderAllowed = value;
                        this.OnPropertyChanged(() => this.IsDragReorderAllowed);
                    }
                }
            }
        }
        // << radganttview-features-drag-and-drop-dragdrop-drag-reorder-block_1-cs

        // >> radganttview-features-drag-and-drop-dragdrop-drag-reorder-block_2-cs
        public class CustomGanttDragDropBehavior : GanttDragDropBehavior
        {
            protected override bool CanStartDrag(SchedulingDragDropState state)
            {
                if (state.IsReorderOperation)
                {
                    return ((CustomGanttTask)state.DraggedItem).IsDragReorderAllowed;
                }

                return base.CanStartDrag(state);
            }
        }
        // << radganttview-features-drag-and-drop-dragdrop-drag-reorder-block_2-cs
    }
}