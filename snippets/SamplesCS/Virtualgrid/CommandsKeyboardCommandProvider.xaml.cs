using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Telerik.Windows.Controls.VirtualGrid;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class CommandsKeyboardCommandProvider : Window
    {
        private RadVirtualGrid VirtualGrid = new RadVirtualGrid();

        public CommandsKeyboardCommandProvider()
        {
            this.InitializeComponent();
        }

        // >> radvirtualgrid-commands-keyboard-command-provider-block_1-cs
        public class CustomKeyboardCommandProvider : DefaultKeyboardCommandProvider
        {
            private RadVirtualGrid dataControl;

            public CustomKeyboardCommandProvider(RadVirtualGrid dataControl)
                : base(dataControl)
            {
                this.dataControl = dataControl;
            }

            public override IEnumerable<System.Windows.Input.ICommand> ProvideCommandsForKey(System.Windows.Input.Key key)
            {
                List<ICommand> commandsToExecute = base.ProvideCommandsForKey(key).ToList();

                if (key == Key.Right)
                {
                    commandsToExecute.Clear();
                    commandsToExecute.Add(RadVirtualGridCommands.MoveNext);
                    commandsToExecute.Add(RadVirtualGridCommands.BeginEdit);
                }

                return commandsToExecute;
            }
        }
        // << radvirtualgrid-commands-keyboard-command-provider-block_1-cs

        private void Block2()
        {
            // >> radvirtualgrid-commands-keyboard-command-provider-block_2-cs
            this.VirtualGrid.KeyboardCommandProvider = new CustomKeyboardCommandProvider(this.VirtualGrid);
            // << radvirtualgrid-commands-keyboard-command-provider-block_2-cs
        }

    }
}