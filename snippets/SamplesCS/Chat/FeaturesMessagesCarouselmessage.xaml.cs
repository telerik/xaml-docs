using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesMessagesCarouselmessage : Window
    {
        public FeaturesMessagesCarouselmessage()
        {
            this.InitializeComponent();
        }

        private Author currentAuthor = new Author("Author");
        private RadChat chat = new RadChat();

        private void AddCarouselMessage()
        {
            // >> radchat-features-messages-carouselmessage-example_1_defining_a_carouselmessage-cs
            List<ImageCardMessage> imageCards = new List<ImageCardMessage>();

            ImageCardMessage imageCardMessagePlane = new ImageCardMessage(this.currentAuthor);
            imageCardMessagePlane.ImageSource = new BitmapImage(new Uri("/Images/Filhas.png", UriKind.RelativeOrAbsolute));
            imageCardMessagePlane.Title = "Filhas";
            imageCardMessagePlane.CardOrientation = CardOrientation.Portrait;
            imageCardMessagePlane.ImageDisplayMode = ImageDisplayMode.Stretch;

            imageCards.Add(imageCardMessagePlane);

            ImageCardMessage imageCardMessageShip = new ImageCardMessage(this.currentAuthor);
            imageCardMessageShip.ImageSource = new BitmapImage(new Uri("/Images/Casadapaz.png", UriKind.RelativeOrAbsolute));
            imageCardMessageShip.Title = "Casadapaz";
            imageCardMessageShip.CardOrientation = CardOrientation.Portrait;
            imageCardMessageShip.ImageDisplayMode = ImageDisplayMode.Stretch;

            imageCards.Add(imageCardMessageShip);

            ImageCardMessage imageCardMessageTrain = new ImageCardMessage(this.currentAuthor);
            imageCardMessageTrain.ImageSource = new BitmapImage(new Uri("/Images/Hotelresidential.png", UriKind.RelativeOrAbsolute));
            imageCardMessageTrain.Title = "Hotelresidential";
            imageCardMessageTrain.CardOrientation = CardOrientation.Portrait;
            imageCardMessageTrain.ImageDisplayMode = ImageDisplayMode.Stretch;

            imageCards.Add(imageCardMessageTrain);

            CarouselMessage carouselMessage = new CarouselMessage(MessageDisplayPosition.Overlay, this.currentAuthor, imageCards);

            this.chat.AddMessage(carouselMessage);
            // << radchat-features-messages-carouselmessage-example_1_defining_a_carouselmessage-cs
        }
    }
}