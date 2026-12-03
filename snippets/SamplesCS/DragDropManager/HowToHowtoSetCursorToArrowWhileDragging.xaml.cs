using Telerik.Windows.Controls;
using System;
using System.Windows;
using Telerik.Windows.DragDrop;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.DragDropManagerCode
{
    public partial class HowToHowtoSetCursorToArrowWhileDragging : Window
    {
        RadListBox SampleListBox;
        public HowToHowtoSetCursorToArrowWhileDragging()
        {
            this.InitializeComponent();
        }

        // >> dragdropmanager-how-to-howto-set-cursor-to-arrow-while-dragging-block_1-cs
        //Subscribing to the GiveFeedback event
        public void SubscribeToGiveFeedbackEvent()
        {
            DragDropManager.AddGiveFeedbackHandler(SampleListBox, OnGiveFeedBack);
        }

        //Handling the GiveFeedback event
        private void OnGiveFeedBack(object sender, Telerik.Windows.DragDrop.GiveFeedbackEventArgs args)
        {
            args.SetCursor(Cursors.Arrow);
            args.Handled = true;
        }
        // << dragdropmanager-how-to-howto-set-cursor-to-arrow-while-dragging-block_1-cs
    }
}

