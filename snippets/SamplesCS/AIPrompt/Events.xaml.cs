using System;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.AIPrompt
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radaiprompt-events-using_the_promptrequest_event_to_add_a_new_response_in_the_aiprompt_control-cs
        private void OnPromptRequested(object sender, PromptRequestEventArgs e)
        {
            RadAIPrompt radAIPrompt = (RadAIPrompt)sender;

            //You can pass the e.InputText property to your AI model, in order to receive a response.

            AIPromptOutputItemModel responseAIPromptOutputItemModel = new AIPromptOutputItemModel()
            {
                Title = "My Title",
                InputText = e.InputText,
                ResponseText = "My AI model response", // Here you can set the string value returned from your AI model
            };

            //Adding the response from your AI model to the RadAIPrompt control
            radAIPrompt.OutputItems.Add(responseAIPromptOutputItemModel);
        }
        // << radaiprompt-events-using_the_promptrequest_event_to_add_a_new_response_in_the_aiprompt_control-cs
    }
}