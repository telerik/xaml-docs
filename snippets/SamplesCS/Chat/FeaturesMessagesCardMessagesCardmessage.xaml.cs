using System;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesMessagesCardMessagesCardmessage : Window
    {
        RadChat chat = new RadChat();
        Author currentAuthor = new Author("Author");
        public FeaturesMessagesCardMessagesCardmessage()
        {
            this.InitializeComponent();
            // >> radchat-features-messages-card-messages-cardmessage-example_1_defining_an_cardmessage-cs
            CardMessage cardMEssage = new CardMessage(this.currentAuthor);
            cardMEssage.ActionResultsOrientation = Orientation.Vertical;
            cardMEssage.Title = "Peter Johnson";
            cardMEssage.SubTitle = "Senior Front-end Developer ";
            cardMEssage.Text = "Peter has an experience of 5 years as a front-end developer.";

            chat.AddMessage(cardMEssage);
            // << radchat-features-messages-card-messages-cardmessage-example_1_defining_an_cardmessage-cs
        }


    }
}