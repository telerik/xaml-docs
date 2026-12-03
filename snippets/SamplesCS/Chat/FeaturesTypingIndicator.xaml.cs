using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesTypingIndicator : Window
    {
        public FeaturesTypingIndicator()
        {
            this.InitializeComponent();
        }

        private Author currentAuthor = new Author("Author");
        private Author otherAuthor = new Author("Other Author");
        private RadChat chat = new RadChat();

        private void SetTypingIndicator()
        {
            // >> radchat-features-typing-indicator-example_1_setting_the_typingindicator-cs
            var textMessage = new TextMessage(this.currentAuthor, "Hello", "sent");
            textMessage.InlineViewModel.StatusVisibility = Visibility.Visible;

            this.chat.AddMessage(textMessage);

            this.chat.TypingIndicatorText = this.otherAuthor.Name + " is typing...";
            this.chat.TypingIndicatorVisibility = Visibility.Visible;
            this.chat.TypingIndicatorIcon = new BitmapImage(new Uri("/Images/PeterJohnson.jpeg", UriKind.RelativeOrAbsolute));
            // << radchat-features-typing-indicator-example_1_setting_the_typingindicator-cs
        }
    }
}