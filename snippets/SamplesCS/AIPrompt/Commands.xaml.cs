using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.AIPrompt
{
    public partial class Commands : Window
    {
        public Commands()
        {
            this.InitializeComponent();
        }

        // >> radaiprompt-commands-creating_an_aipromptcommand_instance-cs
        public class MyViewModel
        {
            public MyViewModel()
            {
                AIPromptCommand simplifyCommand = new AIPromptCommand()
                {
                    Command = new DelegateCommand(OnSimplifyCommandExecuted),
                    Text = "Simplify",
                };

                this.MyCommands = new ObservableCollection<AIPromptCommandBase>()
                    {
                        simplifyCommand
                    };
            }

            public ObservableCollection<AIPromptCommandBase> MyCommands { get; set; }

            private void OnSimplifyCommandExecuted(object obj)
            {
                MessageBox.Show("SimplifyCommand Executed");
            }
        }
        // << radaiprompt-commands-creating_an_aipromptcommand_instance-cs
    }

    // >> radaiprompt-commands-defining_an_icommand_property_in_the_view_model-cs
    public class MyViewModel
    {
        public MyViewModel()
        {
            this.PromptRequestCommand = new DelegateCommand(OnPromptRequestCommandExecuted);
        }

        public ICommand PromptRequestCommand { get; set; }

        private void OnPromptRequestCommandExecuted(object obj)
        {
            //Execute your logic here when the PromptRequestCommand of RadAIPrompt is executed
        }
    }
    // << radaiprompt-commands-defining_an_icommand_property_in_the_view_model-cs

}
namespace WpfApplication.SamplesCS.AIPrompt.ViewModels
{
    // >> radaiprompt-commands-creating_an_aipromptcommandgroup_instance-cs
    public class MyViewModel
    {
        public MyViewModel()
        {
            AIPromptCommand simplifyCommand = new AIPromptCommand()
            {
                Command = new DelegateCommand(OnSimplifyCommandExecuted),
                Text = "Simplify"
            };

            AIPromptCommand extendCommand = new AIPromptCommand()
            {
                Command = new DelegateCommand(OnExtendCommandExecuted),
                Text = "Extend"
            };

            AIPromptCommandGroup aIPromptCommandGroup = new AIPromptCommandGroup()
            {
                Text = "Commands group"
            };

            List<AIPromptCommand> commands = new List<AIPromptCommand>()
                  {
                      simplifyCommand,
                      extendCommand
                  };

            aIPromptCommandGroup.Commands = commands;

            this.MyCommands = new ObservableCollection<AIPromptCommandBase>()
                  {
                aIPromptCommandGroup
            };
        }

        public ObservableCollection<AIPromptCommandBase> MyCommands { get; set; }

        private void OnSimplifyCommandExecuted(object obj)
        {
            MessageBox.Show("SimplifyCommand Executed");
        }

        private void OnExtendCommandExecuted(object obj)
        {
            MessageBox.Show("ExtendCommand Executed");
        }
    }
    // << radaiprompt-commands-creating_an_aipromptcommandgroup_instance-cs
}