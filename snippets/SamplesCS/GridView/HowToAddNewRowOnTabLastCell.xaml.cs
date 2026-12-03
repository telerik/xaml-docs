using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Windows.Input;
using Telerik.Windows.Controls.GridView;
using System.Linq;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class HowToAddNewRowOnTabLastCell : Window
    {
        public HowToAddNewRowOnTabLastCell()
        {
            this.InitializeComponent();
        }

        // >> radgridview-how-to-add-new-row-on-tab-last-cell-example_1_handling_the_tab_key-cs
        public class CustomKeyboardCommandProvider : DefaultKeyboardCommandProvider
        {
            private RadGridView parentGrid;

            public CustomKeyboardCommandProvider(GridViewDataControl dataControl) : base(dataControl)
            {
                this.parentGrid = (RadGridView)dataControl;
            }

            public override IEnumerable<ICommand> ProvideCommandsForKey(Key key)
            {
                List<ICommand> commandsToExecute = base.ProvideCommandsForKey(key).ToList();

                // check if the tab key was hit
                if (key == Key.Tab)
                {
                    // get the last column index
                    var lastcolumnIndex = parentGrid.Columns.Count - 1;
                    // check if the current column is the last one
                    var isLastColumn = parentGrid.CurrentCell.Column == parentGrid.Columns[lastcolumnIndex];

                    // get the last row index
                    var lastRowIndex = parentGrid.Items.Count - 1;
                    // check if the current row is the last one
                    var isLastRow = parentGrid.Items.IndexOf(parentGrid.SelectedItem) == lastRowIndex;

                    // check if we're at the last cell
                    if (isLastColumn && isLastRow)
                    {
                        // remove all commands to execute
                        commandsToExecute.Clear();

                        // commit any changes if we're on the last column of the newest row
                        if (parentGrid.Items.IsAddingNew)
                        {
                            commandsToExecute.Add(RadGridViewCommands.CommitEdit);
                        }

                        // insert the new row and set it's focus to the first cell
                        commandsToExecute.Add(RadGridViewCommands.BeginInsert);
                        parentGrid.CurrentColumn = parentGrid.Columns[0];
                    }
                }

                return commandsToExecute;
            }
        }
        // << radgridview-how-to-add-new-row-on-tab-last-cell-example_1_handling_the_tab_key-cs
    }
}