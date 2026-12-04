using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class FeaturesPredefinedDialogs : Window
    {
        public FeaturesPredefinedDialogs()
        {
            this.InitializeComponent();
            // >> radwindow-features-predefined-dialogs-block_17-cs
            DialogParameters parameters = new DialogParameters();
            parameters.Content = "Are you sure?";
            parameters.DefaultFocusedButton = ResponseButton.Cancel;
            RadWindow.Confirm(parameters);
            // << radwindow-features-predefined-dialogs-block_17-cs

            // >> radwindow-features-predefined-dialogs-block_3-cs
            RadWindow.Alert("Hello");
            // << radwindow-features-predefined-dialogs-block_3-cs
        }


        // >> radwindow-features-predefined-dialogs-block_1-cs
        void ShowAlert()
        {
            RadWindow.Alert(new DialogParameters()
            {
                Content = "Hello",
                Closed = this.OnClosed

            });
        }
        private void OnClosed(object sender, WindowClosedEventArgs e)
        {
            var result = e.DialogResult;
            if (result == true)
            {
                // handle confirmation
            }
        }
        // << radwindow-features-predefined-dialogs-block_1-cs


        class Wrapper
        {
            // >> radwindow-features-predefined-dialogs-block_5-cs
            public void ShowAlert()
            {
                RadWindow.Alert("Hello", this.OnClosed);
            }
            private void OnClosed(object sender, WindowClosedEventArgs e)
            {
                var result = e.DialogResult;
                if (result == true)
                {
                    // handle confirmation
                }
            }
            // << radwindow-features-predefined-dialogs-block_5-cs
        }

        class Wrapper2
        {
            // >> radwindow-features-predefined-dialogs-block_7-cs

            void ShowConfirm()
            {
                RadWindow.Confirm(new DialogParameters()
                {
                    Content = "Are you sure ?",
                    Closed = this.OnClosed,
                });
            }
            private void OnClosed(object sender, WindowClosedEventArgs e)
            {
                var result = e.DialogResult;
                if (result == true)
                {
                    // handle confirmation
                }
            }
            // << radwindow-features-predefined-dialogs-block_7-cs
        }

        class Wrapper6
        {
            // >> radwindow-features-predefined-dialogs-block_9-cs
            public void ShowConfirm()
            {
                RadWindow.Confirm("Are you sure?", this.OnClosed);
            }
            private void OnClosed(object sender, WindowClosedEventArgs e)
            {
                var result = e.DialogResult;
                if (result == true)
                {
                    // handle confirmation
                }
            }
            // << radwindow-features-predefined-dialogs-block_9-cs
        }


        class Wrapper5
        {
            // >> radwindow-features-predefined-dialogs-block_11-cs
            void ShowPrompt()
            {
                RadWindow.Prompt(new DialogParameters()
                {
                    Content = "Enter your name:",
                    Closed = this.OnClosed
                });
            }
            private void OnClosed(object sender, WindowClosedEventArgs e)
            {
                var result = e.PromptResult;
                var message = "Hello " + result + "!";
            }
            // << radwindow-features-predefined-dialogs-block_11-cs
        }
        class Wrapper4
        {
            // >> radwindow-features-predefined-dialogs-block_13-cs
            public void ShowPrompt()
            {
                RadWindow.Prompt("Enter your name:", this.OnClosed);
            }
            private void OnClosed(object sender, WindowClosedEventArgs e)
            {
                var result = e.PromptResult;
                var message = "Hello " + result + "!";
            }
            // << radwindow-features-predefined-dialogs-block_13-cs
        }

        class Wrapper3
        {
            // >> radwindow-features-predefined-dialogs-block_15-cs
            public void ShowPrompt()
            {
                RadWindow.Prompt("Enter your name:", this.OnClosed, "John Doe");
            }
            private void OnClosed(object sender, WindowClosedEventArgs e)
            {
                var result = e.PromptResult;
                var message = "Hello " + result + "!";
            }
            // << radwindow-features-predefined-dialogs-block_15-cs
        }

    }
}