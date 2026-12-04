using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Windows.Controls;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesMessagesListmessage : Window
    {
        public FeaturesMessagesListmessage()
        {
            this.InitializeComponent();
        }

        private Author currentAuthor = new Author("Author");
        private RadChat chat = new RadChat();

        private void AddListMessage()
        {
            // >> radchat-features-messages-listmessage-example_1_defining_an_listmessage-cs
            List<string> coffee = new List<string>();
            coffee.Add("Caffe Latte");
            coffee.Add("Cafe mocha");
            coffee.Add("Frappuccino");
            coffee.Add("Cuban espresso");
            coffee.Add("Iced Coffee");
            coffee.Add("Americano");

            ListMessage listMessageInline = new ListMessage(MessageDisplayPosition.Inline, this.currentAuthor, coffee, SelectionMode.Single);

            this.chat.AddMessage(listMessageInline);
            // << radchat-features-messages-listmessage-example_1_defining_an_listmessage-cs
        }
    }
}