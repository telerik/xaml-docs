using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesSuggestedActions : Window
    {
        // >> radchat-features-suggested-actions-example_1_adding_suggestedaction-cs

        private Author currentAuthor;
        private Author otherAuthor;

        public FeaturesSuggestedActions()
        {
            InitializeComponent();

            currentAuthor = new Author("1") { Name = "Peter" };
            otherAuthor = new Author("2") { Name = "Steven" };
            this.chat.CurrentAuthor = currentAuthor;

            var textMessage = new TextMessage(this.currentAuthor, "Hello", "sent");
            textMessage.InlineViewModel.StatusVisibility = Visibility.Visible;

            this.chat.AddMessage(textMessage);

            this.chat.SuggestedActions.Add(new SuggestedAction("Hi, there!"));
        }
        // << radchat-features-suggested-actions-example_1_adding_suggestedaction-cs

        // >> radchat-features-suggested-actions-example_2_handling_the_suggestedactionreported_event-cs

        private void Chat_SuggestedActionReported(object sender, SuggestedActionsEventArgs e)
        {
            if (e.Text == "Hi, there!")
            {
                e.CloseAfterReport = false;
                e.PostResultInline = false;

                this.chat.AddMessage(this.otherAuthor, e.Text);
            }
        }
        // << radchat-features-suggested-actions-example_2_handling_the_suggestedactionreported_event-cs
    }
}