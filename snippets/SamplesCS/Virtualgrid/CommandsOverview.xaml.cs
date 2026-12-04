using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls.VirtualGrid;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class CommandsOverview : Window
    {
        public CommandsOverview()
        {
            this.InitializeComponent();
        }

        private class ButtonClickExample1
        {
            private RadVirtualGrid VirtualGrid = new RadVirtualGrid();

            // >> radvirtualgrid-commands-overview-block_1-cs
            private void Button1_Click(object sender, RoutedEventArgs e)
            {
                var moveDownCommand = RadVirtualGridCommands.MoveDown as RoutedUICommand;
                var selectCommand = RadVirtualGridCommands.SelectCurrentUnit as RoutedUICommand;
                var deleteCommand = RadVirtualGridCommands.Delete as RoutedUICommand;
                moveDownCommand.Execute(null, this.VirtualGrid);
                selectCommand.Execute(null, this.VirtualGrid);
                deleteCommand.Execute(null, this.VirtualGrid);
            }
            // << radvirtualgrid-commands-overview-block_1-cs
        }

        private class ButtonClickExample2
        {
            private RadVirtualGrid VirtualGrid = new RadVirtualGrid();

            // >> radvirtualgrid-commands-overview-block_2-cs
            private void Button1_Click(object sender, RoutedEventArgs e)
            {
                this.VirtualGrid.PendingCommands.Add(RadVirtualGridCommands.MoveDown);
                this.VirtualGrid.PendingCommands.Add(RadVirtualGridCommands.SelectCurrentUnit);
                this.VirtualGrid.PendingCommands.Add(RadVirtualGridCommands.Delete);
                this.VirtualGrid.ExecutePendingCommand();
            }
            // << radvirtualgrid-commands-overview-block_2-cs
        }

    }
}