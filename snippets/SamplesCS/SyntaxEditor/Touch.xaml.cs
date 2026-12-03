using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Input.Touch;
using Telerik.Windows.Controls.SyntaxEditor.UI;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class Touch : Window
    {
        RadSyntaxEditor syntaxEditor;
        public Touch()
        {
            this.InitializeComponent();
            // >> radsyntaxeditor-touch-block_2-cs
            this.syntaxEditor.TouchMarkerDragDistance = 40;
            // << radsyntaxeditor-touch-block_2-cs
        }
    }
    class Wrapper : BaseWrapper2
    {

        // >> radsyntaxeditor-touch-block_1-cs
        protected override void InitializeTouch(SyntaxEditorPresenter presenter)
        {
            TouchManager.AddSwipeEventHandler(presenter, new SwipeEventHandler(OnSwipe));
            base.InitializeTouch(presenter);
        }

        private void OnSwipe(object sender, SwipeEventArgs args)
        {
            // your custom logic for swiping
            args.Handled = true; // you can omit this if your custom logic does not contradict with the default logic
        }
        // << radsyntaxeditor-touch-block_1-cs
    }
    class BaseWrapper2
    {
        protected virtual void InitializeTouch(SyntaxEditorPresenter presenter)
        {
            TouchManager.AddSwipeEventHandler(presenter, new SwipeEventHandler(OnSwipe));
        }
        private void OnSwipe(object sender, SwipeEventArgs args)
        {
            // default logic for swiping
            args.Handled = true;
        }
    }
}