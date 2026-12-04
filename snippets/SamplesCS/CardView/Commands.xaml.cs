using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.CardView;

namespace WpfApplication.SamplesCS.CardView
{
    public partial class Commands : Window
    {
        public Commands()
        {
            this.InitializeComponent();

            // >> radcardview-commands-block_4-cs
            this.cardView.KeyboardCommandProvider = new CustomKeyboardCommandProvider(this.cardView);
            // << radcardview-commands-block_4-cs
        }

        // >> radcardview-commands-block_1-cs
        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            var moveDownCommand = RadCardViewCommands.MoveDown as RoutedUICommand;
            var collapseCommand = RadCardViewCommands.CollapseCardViewItem as RoutedUICommand;
            moveDownCommand.Execute(null, this.cardView);
            collapseCommand.Execute(null, this.cardView);
        }
        // << radcardview-commands-block_1-cs

        // >> radcardview-commands-block_2-cs
        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            this.cardView.PendingCommands.Add(RadCardViewCommands.MoveDown);
            this.cardView.PendingCommands.Add(RadCardViewCommands.CollapseCardViewItem);
            this.cardView.ExecutePendingCommand();
        }
        // << radcardview-commands-block_2-cs

        // >> radcardview-commands-block_3-cs
        public class CustomKeyboardCommandProvider : DefaultKeyboardCommandProvider
        {
            private RadCardView parentCardView;

            public CustomKeyboardCommandProvider(RadCardView cardView)
             : base(cardView)
            {
                this.parentCardView = cardView;
            }

            public override IEnumerable<ICommand> ProvideCommandsForKey(Key key)
            {
                List<ICommand> commandsToExecute = base.ProvideCommandsForKey(key).ToList();

                if (key == Key.Enter)
                {
                    commandsToExecute.Clear();
                    commandsToExecute.Add(RadCardViewCommands.CommitEdit);
                    commandsToExecute.Add(RadCardViewCommands.MoveNext);
                    commandsToExecute.Add(RadCardViewCommands.BeginEdit);
                }

                return commandsToExecute;
            }
        }
        // << radcardview-commands-block_3-cs


    }
}