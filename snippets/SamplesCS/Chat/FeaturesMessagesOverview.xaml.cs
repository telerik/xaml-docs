using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesMessagesOverview : Window
    {
        private RadChat chat;
        private Author currentAuthor;
        private Author otherAuthor;

        public FeaturesMessagesOverview()
        {
            this.InitializeComponent();
        }

        // >> radchat-features-messages-overview-example_1_handling_the_sendmessage_event-cs
        private void Chat_SendMessage_(object sender, SendMessageEventArgs e)
        {
            var author = e.Message.Author;
            if (author == this.chat.CurrentAuthor)
            {
                this.chat.AddMessage(this.currentAuthor, (e.Message as TextMessage).Text);
                this.chat.AddMessage(this.otherAuthor, "Hello world!");

                e.Handled = true;
            }
        }
        // << radchat-features-messages-overview-example_1_handling_the_sendmessage_event-cs
    }
}