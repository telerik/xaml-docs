using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TaskBoard
{
    public partial class KeyProperties : Window
    {
        public KeyProperties()
        {
            this.InitializeComponent();
            // >> radtaskboard-key-properties-block_3-cs
            this.taskBoard.ColumnWidth = 300;
            this.taskBoard.CollapsedColumnWidth = 42;
            // << radtaskboard-key-properties-block_3-cs

            // >> radtaskboard-key-properties-block_4-cs
            this.taskBoard.ColumnHeaderHeight = 40;
            // << radtaskboard-key-properties-block_4-cs

            // >> radtaskboard-key-properties-block_6-cs
            this.taskBoard.ColumnOffset = 10;
            // << radtaskboard-key-properties-block_6-cs
        }



    }
}