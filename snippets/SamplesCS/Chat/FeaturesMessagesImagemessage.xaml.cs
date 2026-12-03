using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls.ConversationalUI;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesMessagesImagemessage : Window
    {
        public FeaturesMessagesImagemessage()
        {
            this.InitializeComponent();
        }

        private Author currentAuthor = new Author("Author");
        private RadChat chat = new RadChat();

        private void AddImageMessage()
        {
            // >> radchat-features-messages-imagemessage-example_1_defining_an_imagemessage-cs
            ImageMessage imageMessage =
                          new ImageMessage(this.currentAuthor, new BitmapImage(new Uri("/Images/dog.jpeg", UriKind.RelativeOrAbsolute)));

            this.chat.AddMessage(imageMessage);
            // << radchat-features-messages-imagemessage-example_1_defining_an_imagemessage-cs
        }

        private void SetImageMessageStretchAndSize()
        {
            // >> radchat-features-messages-imagemessage-example_2_setting_the_stretch_and_size_of_the_message-cs
            ImageMessage imageMessage =
                           new ImageMessage(this.currentAuthor, new BitmapImage(new Uri("/Images/dog.jpeg", UriKind.RelativeOrAbsolute)));

            imageMessage.Stretch = Stretch.Fill;
            imageMessage.Size = new Size(150, 90);

            this.chat.AddMessage(imageMessage);
            // << radchat-features-messages-imagemessage-example_2_setting_the_stretch_and_size_of_the_message-cs
        }
    }
}