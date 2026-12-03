using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Mail;
using System.Net.WebSockets;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class HowToConnectToAzureBotService : Window
    {
        RadChat radChat = new RadChat();
        Author BotAuthor;
        Author ClientAuthor;
        public HowToConnectToAzureBotService()
        {
            this.InitializeComponent();
            // >> radchat-how-to-connect-to-azure-bot-service-example_1_setting_up_the_radchat-cs
            this.BotAuthor = new Author("Virtual Assistant");
            this.ClientAuthor = new Author("Client");
            this.radChat.CurrentAuthor = this.ClientAuthor;
            this.radChat.TypingIndicatorText = "Virtual Assistance is typing...";
            // << radchat-how-to-connect-to-azure-bot-service-example_1_setting_up_the_radchat-cs

            // >> radchat-how-to-connect-to-azure-bot-service-example_2_setting_up_the_radchat-cs
            Conversation tokenResponse = new DirectLineClient("your direct line secret").Tokens.GenerateTokenForNewConversation();

            this.directLineClient = new DirectLineClient(tokenResponse.Token);
            this.conversation = directLineClient.Conversations.StartConversation();

            this.webSocketClient = new WebSocket(conversation.StreamUrl);
            this.webSocketClient.OnMessage += WebSocketClient_OnMessage;
            this.webSocketClient.Connect();
            // << radchat-how-to-connect-to-azure-bot-service-example_2_setting_up_the_radchat-cs
        }



        // >> radchat-how-to-connect-to-azure-bot-service-example_3_adding_a_carouselmessage_to_the_radchat-cs
        private void HandleCarouselMessage(Activity activity)
        {
            List<ImageCardMessage> cards = new List<ImageCardMessage>();
            var carouselMessage = new CarouselMessage(MessageDisplayPosition.Inline, this.BotAuthor, null)
            {
                CloseAfterReport = true
            };

            foreach (Attachment attachment in activity.Attachments)
            {
                HeroCard card = JsonConvert.DeserializeObject<HeroCard>(attachment.Content.ToString());

                var imageCardMessage = new ImageCardMessage(this.BotAuthor) { Title = card.Title, SubTitle = card.Subtitle, Text = card.Text };
                if (card.Images != null && card.Images.Count > 0)
                {
                    imageCardMessage.ImageSource = this.DownloadImage(card.Images[0].Url);
                }

                foreach (var action in card.Buttons)
                {
                    imageCardMessage.ReportActions.Add(new ValueResponseAction(imageCardMessage)
                    {
                        CommandButtonVisibility = Visibility.Visible,
                        DataObjectValue = action.Value,
                        TextResultValue = action.Title,
                        Text = action.Title
                    });
                }

                cards.Add(imageCardMessage);
            }

            carouselMessage.Source = cards;
            this.radChat.AddMessage(carouselMessage);
        }
        // << radchat-how-to-connect-to-azure-bot-service-example_3_adding_a_carouselmessage_to_the_radchat-cs

        // >> radchat-how-to-connect-to-azure-bot-service-example_4_adding_suggested_action_to_the_radchat-cs
        private void HandleSuggestedActions(Activity activity)
        {
            if (activity.SuggestedActions != null)
            {
                this.radChat.SuggestedActions.Clear();

                if (activity.SuggestedActions != null)
                {
                    foreach (var action in activity.SuggestedActions.Actions)
                    {
                        this.radChat.SuggestedActions.Add(new SuggestedAction(action.Value.ToString()));
                    }
                }
            }
        }
        // << radchat-how-to-connect-to-azure-bot-service-example_4_adding_suggested_action_to_the_radchat-cs
    }
}