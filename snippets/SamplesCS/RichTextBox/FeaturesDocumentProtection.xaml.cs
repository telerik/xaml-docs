using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesDocumentProtection : Window
    {
        public FeaturesDocumentProtection()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void ConfigureUsers()
        {
            // >> radrichtextbox-features-document-protection-block_1-cs
            this.radRichTextBox.Users = new PermissionInfoCollection()
        {
            PermissionInfo.CreateEveryonePermissionInfo(),
                                new PermissionInfo("jmiller", PermissionType.Individual, "James Miller"),
                                new PermissionInfo("jsmith", PermissionType.Individual, "John Smith"),
                                new PermissionInfo("rbrown", PermissionType.Individual, "Robert Brown"),
                                new PermissionInfo("Administrators", PermissionType.Group, "Administrators"),
                            };
            // << radrichtextbox-features-document-protection-block_1-cs

            // >> radrichtextbox-features-document-protection-block_2-cs
            this.radRichTextBox.CurrentUser = new UserInfo("Users", "James Miller", "jmiller", "jmiller@example.com");
            // << radrichtextbox-features-document-protection-block_2-cs

            // >> radrichtextbox-features-document-protection-block_3-cs
            List<UserInfo> CurrentUsers = new List<UserInfo>()
                    {
                        new UserInfo("Users", "James Miller", "jmiller", "jmiller@example.com"),
                        new UserInfo("Administrators", "John Smith", "jsmith", "jsmith@example.com"),
                        new UserInfo("Administrators", "Robert Brown", "rbrown", "rbrown@example.com"),
                    };
            // << radrichtextbox-features-document-protection-block_3-cs

            var dataContext = new { CurrentUsers };
            // >> radrichtextbox-features-document-protection-block_5-cs
            this.comboBoxLoggedUser.ItemsSource = dataContext.CurrentUsers;
            this.comboBoxLoggedUser.SelectedIndex = 0;
            // << radrichtextbox-features-document-protection-block_5-cs
        }

        // >> radrichtextbox-features-document-protection-block_6-cs
        private void comboBoxLoggedUser_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            this.radRichTextBox.CurrentUser = this.comboBoxLoggedUser.SelectedItem as UserInfo;
        }
        // << radrichtextbox-features-document-protection-block_6-cs

        private void ProtectDocument()
        {
            // >> radrichtextbox-features-document-protection-block_8-cs
            this.radRichTextBox.Document.ProtectDocument(DocumentProtectionMode.ReadOnly, "password");
            // << radrichtextbox-features-document-protection-block_8-cs
        }

        private void UnprotectDocument()
        {
            // >> radrichtextbox-features-document-protection-block_9-cs
            this.radRichTextBox.Document.UnprotectDocument("password");
            // << radrichtextbox-features-document-protection-block_9-cs
        }

        private void InsertPermissionRange()
        {
            // >> radrichtextbox-features-document-protection-block_10-cs
            PermissionRangeInfo info = new PermissionRangeInfo();
            info.Type = PermissionType.Individual;
            info.Name = this.radRichTextBox.CurrentUser.Username;
            List<PermissionRangeInfo> infos = new List<PermissionRangeInfo>() { info };
            this.radRichTextBox.InsertPermissionRange(infos);
            // << radrichtextbox-features-document-protection-block_10-cs
        }

    }
}