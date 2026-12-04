using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.TaskBoard;

namespace WpfApplication.SamplesCS.TaskBoard
{
    public partial class FeaturesTaskboardcolumndragdropbehavior : Window
    {
        public FeaturesTaskboardcolumndragdropbehavior()
        {
            this.InitializeComponent();
        }



        // >> radtaskboard-features-taskboardcolumndragdropbehavior-block_2-cs
        public class CustomDragDropBehavior : TaskBoardColumnDragDropBehavior
        {
            public override bool CanDrop(Telerik.Windows.DragDrop.Behaviors.DragDropState state)
            {
                var taskBoardColumnDragDropState = state as TaskBoardColumnDragDropState;
                if (taskBoardColumnDragDropState.TargetColumn.Header.ToString() == "Done")
                {
                    return false;
                }

                return base.CanDrop(state);
            }
        }
        // << radtaskboard-features-taskboardcolumndragdropbehavior-block_2-cs
    }
    // >> radtaskboard-features-taskboardcolumndragdropbehavior-block_3-cs
    public class CustomDragDropBehavior : TaskBoardColumnDragDropBehavior
    {
        public override bool CanStartDrag(Telerik.Windows.DragDrop.Behaviors.DragDropState state)
        {
            var draggedItem = state.DraggedItems.Cast<TaskBoardCardModel>().ToList()[0];
            if (draggedItem.State == "Done")
            {
                return false;
            }

            return base.CanStartDrag(state);
        }
    }
    // << radtaskboard-features-taskboardcolumndragdropbehavior-block_3-cs

    class CustomTask
    {

    }
}