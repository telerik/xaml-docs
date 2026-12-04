using System;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.AIPrompt
{
    public partial class AIPromptGettingStarted : Window
    {
        public AIPromptGettingStarted()
        {
            InitializeComponent();
        }

        // >> radaiprompt-aipromptgettingstarted-handlingpromptrequested-cs
        private void OnPromptRequested(object sender, PromptRequestEventArgs e)
        {
            RadAIPrompt radAIPrompt = (RadAIPrompt)sender;

            //You can pass the e.InputText property to your AI model, in order to receive a response.

            AIPromptOutputItemModel responseAIPromptOutputItemModel = new AIPromptOutputItemModel()
            {
                Title = "Response from your AI model",
                InputText = e.InputText,
                ResponseText = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.", // Here you can set the string value returned from your AI model
            };

            radAIPrompt.OutputItems.Add(responseAIPromptOutputItemModel);
        }
        // << radaiprompt-aipromptgettingstarted-handlingpromptrequested-cs
    }
}