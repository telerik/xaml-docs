using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesMessagesCardMessagesProductcard : Window
    {
        public FeaturesMessagesCardMessagesProductcard()
        {
            this.InitializeComponent();
        }

        private Author currentAuthor = new Author("Author");
        private RadChat chat = new RadChat();

        private void AddProductCard()
        {
            // >> radchat-features-messages-card-messages-productcard-example_1_defining_a_productcard-cs
            ProductCardMessage productCardMessage = new ProductCardMessage(this.currentAuthor);

            productCardMessage.Title = "Health Insurance";
            productCardMessage.SubTitle = "Ensure your health now!";
            productCardMessage.Text = "We offer flexible health insurance packages!";
            productCardMessage.CardOrientation = CardOrientation.Portrait;
            productCardMessage.CloseAfterReport = true;
            productCardMessage.ImageDisplayMode = ImageDisplayMode.Stretch;
            productCardMessage.ImageSource = new BitmapImage(new Uri("/Images/insurance-Geico.png", UriKind.RelativeOrAbsolute));
            productCardMessage.RatingItemsCount = 5;
            productCardMessage.Price = "Starting from 200$/month";
            productCardMessage.Rating = 3;

            this.chat.AddMessage(productCardMessage);
            // << radchat-features-messages-card-messages-productcard-example_1_defining_a_productcard-cs
        }
    }
}