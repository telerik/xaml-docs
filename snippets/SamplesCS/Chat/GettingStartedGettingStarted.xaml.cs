using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class GettingStartedGettingStarted : Window
    {
        public GettingStartedGettingStarted()
        {
            this.InitializeComponent();
        }


        // >> radchat-getting-started-getting-started-example_3_adding_authors_to_radchat-cs
        public partial class MainWindow : Window
        {
            private Author currentAuthor;
            private Author otherAuthor;

            public MainWindow()
            {
                InitializeComponent();

                currentAuthor = new Author("Peter");
                otherAuthor = new Author("Steven");
                this.chat.CurrentAuthor = currentAuthor;
            }
        }
        // << radchat-getting-started-getting-started-example_3_adding_authors_to_radchat-cs

        public partial class MainWindow
        {
            private RadChat chat = new RadChat();

            private void InitializeComponent()
            {
            }

            // >> radchat-getting-started-getting-started-example_5_sendmessage_event_handler-cs

            private void RadChat_SendMessage(object sender, SendMessageEventArgs e)
            {
                // We will handle the event in order to add a new message manually
                e.Handled = true;

                var updatedMessageText = "[Updated from event handler] " + (e.Message as TextMessage).Text;
                this.chat.AddMessage(this.chat.CurrentAuthor, updatedMessageText);
            }
            // << radchat-getting-started-getting-started-example_5_sendmessage_event_handler-cs
        }

        private void RadChat_SendMessage(object sender, SendMessageEventArgs e)
        {

        }
    }
}