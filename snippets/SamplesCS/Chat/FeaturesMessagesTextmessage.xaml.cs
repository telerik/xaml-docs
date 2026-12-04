using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesMessagesTextmessage : Window
    {
        public FeaturesMessagesTextmessage()
        {
            this.InitializeComponent();
        }

        private Author currentAuthor = new Author("Author");
        private RadChat chat = new RadChat();

        private void AddTextMessage()
        {
            // >> radchat-features-messages-textmessage-example_1_defining_a_textmessage-cs
            var textMessage = new TextMessage(this.currentAuthor, "Some text message", "sent", DateTime.Now);
            textMessage.InlineViewModel.StatusVisibility = Visibility.Visible;

            this.chat.AddMessage(textMessage);
            // << radchat-features-messages-textmessage-example_1_defining_a_textmessage-cs
        }
    }
}