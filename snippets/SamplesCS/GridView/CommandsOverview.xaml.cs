using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class CommandsOverview : Window
    {
        private RadGridView clubsGrid;

        public CommandsOverview()
        {
            this.InitializeComponent();

            // >> radgridview-commands-overview-example_5_initializing_raddiagramcommands-cs      
            ICommand deleteCommand = RadGridViewCommands.Delete;
            ICommand beginInsertCommand = RadGridViewCommands.BeginInsert;
            ICommand cancelRowEditCommand = RadGridViewCommands.CancelRowEdit;
            ICommand commitEditCommand = RadGridViewCommands.CommitEdit;
            // << radgridview-commands-overview-example_5_initializing_raddiagramcommands-cs
        }

        // >> radgridview-commands-overview-example_1_executing_different_commands-cs
        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            var moveDownCommand = RadGridViewCommands.MoveDown as RoutedUICommand;
            var selectCommand = RadGridViewCommands.SelectCurrentUnit as RoutedUICommand;
            var deleteCommand = RadGridViewCommands.Delete as RoutedUICommand;
            moveDownCommand.Execute(null, this.clubsGrid);
            selectCommand.Execute(null, this.clubsGrid);
            deleteCommand.Execute(null, this.clubsGrid);
        }
        // << radgridview-commands-overview-example_1_executing_different_commands-cs

        // >> radgridview-commands-overview-example_2_executing_different_commands_with_the_executependingcommand_method-cs
        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            this.clubsGrid.PendingCommands.Add(RadGridViewCommands.MoveDown);
            this.clubsGrid.PendingCommands.Add(RadGridViewCommands.SelectCurrentUnit);
            this.clubsGrid.PendingCommands.Add(RadGridViewCommands.Delete);
            this.clubsGrid.ExecutePendingCommand();
        }
        // << radgridview-commands-overview-example_2_executing_different_commands_with_the_executependingcommand_method-cs        
    }
}