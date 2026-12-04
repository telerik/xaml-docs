using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesMessagesCardMessagesImagecard : Window
    {
        public FeaturesMessagesCardMessagesImagecard()
        {
            this.InitializeComponent();
        }

        private Author currentAuthor = new Author("Author");
        private RadChat chat = new RadChat();

        private void AddImageCard()
        {
            // >> radchat-features-messages-card-messages-imagecard-example_1_defining_an_imagecard-cs
            ImageCardMessage imageCardMessage = new ImageCardMessage(this.currentAuthor);
            imageCardMessage.ImageSource = new BitmapImage(new Uri("/Images/PeterJohnson.jpg", UriKind.RelativeOrAbsolute));
            imageCardMessage.Title = "Peter Johnson";
            imageCardMessage.SubTitle = "Senior Front-end Developer";
            imageCardMessage.Text = "Peter has an experience of 5 years as a front-end developer.";

            this.chat.AddMessage(imageCardMessage);
            // << radchat-features-messages-card-messages-imagecard-example_1_defining_an_imagecard-cs
        }
    }
}