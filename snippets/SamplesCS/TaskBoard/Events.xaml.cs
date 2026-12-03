using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.TaskBoard
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radtaskboard-events-block_1-cs
        private void TaskBoard_AutoGeneratingColumn(object sender, Telerik.Windows.Controls.TaskBoardAutoGeneratingColumnEventArgs e)
        {
            var column = e.Column;
        }
        // << radtaskboard-events-block_1-cs

        // >> radtaskboard-events-block_2-cs
        private void TaskBoard_AutoGeneratingItem(object sender, Telerik.Windows.Controls.TaskBoardAutoGeneratingItemEventArgs e)
        {
            var cardModel = e.Item;
        }
        // << radtaskboard-events-block_2-cs

        // >> radtaskboard-events-block_3-cs
        private void RadTaskBoard_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count > 0)
            {
                var selectedItem = e.AddedItems[0];
            }
        }
        // << radtaskboard-events-block_3-cs

    }
}