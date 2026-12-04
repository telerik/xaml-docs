using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesMessagesGifmessage : Window
    {
        public FeaturesMessagesGifmessage()
        {
            this.InitializeComponent();
        }

        private Author currentAuthor = new Author("Author");
        private RadChat chat = new RadChat();

        private void AddGifMessage()
        {
            // >> radchat-features-messages-gifmessage-example_1_defining_a_gifmessage-cs
            GifMessage gifMessage = new GifMessage(this.currentAuthor, new Uri("/Images/pbox.gif", UriKind.Relative));

            this.chat.AddMessage(gifMessage);
            // << radchat-features-messages-gifmessage-example_1_defining_a_gifmessage-cs
        }
    }
}