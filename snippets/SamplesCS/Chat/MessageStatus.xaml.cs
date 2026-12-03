using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class MessageStatus : Window
    {
        public MessageStatus()
        {
            this.InitializeComponent();
        }

        private RadChat radChat = new RadChat();

        private void CreateMessageAndSetStatus()
        {
            // >> radchat-message-status-creating_a_new_message_and_setting_the_message_status-cs
            var message = new TextMessage(this.radChat.CurrentAuthor, "Hi there ☺");
            message.InlineViewModel.StatusVisibility = Visibility.Visible;
            message.InlineViewModel.Status = "Sent";
            this.radChat.AddMessage(message);
            // << radchat-message-status-creating_a_new_message_and_setting_the_message_status-cs
        }

        private void UpdateMessageStatus()
        {
            // >> radchat-message-status-updating_the_message_status-cs
            var message = this.radChat.GetMessageByIndex(0) as TextMessage;
            message.InlineViewModel.Status = "Delivered";
            // << radchat-message-status-updating_the_message_status-cs
        }
    }
}