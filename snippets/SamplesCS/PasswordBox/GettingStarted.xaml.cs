using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.PasswordBox
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        // >> radpasswordbox-getting-started-block_4-cs
        public class ViewModel
        {
            public System.Windows.Input.ICommand LoginCommand { get; set; }
            public ViewModel()
            {
                LoginCommand = new DelegateCommand(OnLoginCommand_Executed);
            }

            private void OnLoginCommand_Executed(object obj)
            {
                var passwordBox = obj as RadPasswordBox;
                if (passwordBox != null)
                {
                    // actual entered password
                    var password = passwordBox.Password;
                }
            }
        }
        // << radpasswordbox-getting-started-block_4-cs

        public class DelegateCommand : System.Windows.Input.ICommand
        {
            private readonly System.Action<object> execute;

            public DelegateCommand(System.Action<object> execute)
            {
                this.execute = execute;
            }

            public event System.EventHandler CanExecuteChanged;

            public bool CanExecute(object parameter)
            {
                return true;
            }

            public void Execute(object parameter)
            {
                this.execute(parameter);
            }
        }

    }
}