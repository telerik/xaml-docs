using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Windows.Input;
using Telerik.Windows.Controls.GridView;
using System.Linq;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class CommandsKeyboardcommandprovider : Window
    {
        private RadGridView radGridView;
        public CommandsKeyboardcommandprovider()
        {
            this.InitializeComponent();

            // >> radgridview-commands-keyboardcommandprovider-block_2-cs
            this.radGridView.KeyboardCommandProvider = new CustomKeyboardCommandProvider(this.radGridView);
            // << radgridview-commands-keyboardcommandprovider-block_2-cs
        }

        // >> radgridview-commands-keyboardcommandprovider-block_1-cs
        public class CustomKeyboardCommandProvider : DefaultKeyboardCommandProvider
        {
            private GridViewDataControl parentGrid;

            public CustomKeyboardCommandProvider(GridViewDataControl grid)
             : base(grid)
            {
                this.parentGrid = grid;
            }

            public override IEnumerable<ICommand> ProvideCommandsForKey(Key key)
            {
                List<ICommand> commandsToExecute = base.ProvideCommandsForKey(key).ToList();

                if (key == Key.Enter)
                {
                    commandsToExecute.Clear();
                    commandsToExecute.Add(RadGridViewCommands.CommitEdit);
                    commandsToExecute.Add(RadGridViewCommands.MoveNext);
                    commandsToExecute.Add(RadGridViewCommands.BeginEdit);
                }

                return commandsToExecute;
            }
        }
        // << radgridview-commands-keyboardcommandprovider-block_1-cs

       
    }
}