using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public class Club
    {
        public string Name { get; set; }
        public int StadiumCapacity { get; set; }
        public DateTime Established { get; set; }
    }

    public partial class FeaturesMessagesDataformmessage : Window
    {
        public FeaturesMessagesDataformmessage()
        {
            this.InitializeComponent();
        }

        private Author currentAuthor = new Author("Author");
        private RadChat chat = new RadChat();

        private void AddDataFormMessage()
        {
            // >> radchat-features-messages-dataformmessage-example_1_defining_a_dataformmessage-cs
            Club chelsea = new Club()
            {
                Name = "Chelsea",
                StadiumCapacity = 42055,
                Established = new DateTime(1905, 1, 1)
            };

            List<string> listProperties = new List<string>();

            listProperties.Add("Name");
            listProperties.Add("StadiumCapacity");
            listProperties.Add("Established");

            DataFormMessage dataFormMessage
        = new DataFormMessage(MessageDisplayPosition.Inline, this.currentAuthor, chelsea, listProperties);
            this.chat.AddMessage(dataFormMessage);
            // << radchat-features-messages-dataformmessage-example_1_defining_a_dataformmessage-cs
        }
    }
}