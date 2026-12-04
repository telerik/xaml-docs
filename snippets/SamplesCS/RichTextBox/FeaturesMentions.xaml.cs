using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Telerik.Windows.Documents.UI.Mentions;
using System.Windows.Media.Imaging;
using Telerik.Windows.Documents.Model;
using System.IO;
using System.Xml;
using System.Windows.Markup;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesMentions : Window
    {
        public FeaturesMentions()
        {
            this.InitializeComponent();
        }

        // >> radrichtextbox-features-mentions-block_2-cs
        List<PersonMentionItem> personMentionItems = new List<PersonMentionItem>() {
                new PersonMentionItem() { Name = "Maria Anders", Mail = "manders@somecompany.com", ImageSource = new BitmapImage(new Uri("../../../../Images/manders.png", UriKind.Relative)) },
                new PersonMentionItem() { Name = "Antonio Taquería", Mail = "ataqueria@somecompany.com", ImageSource = new BitmapImage(new Uri("../../../../Images/ataqueria.png", UriKind.Relative)) },
                new PersonMentionItem() { Name = "Thomas Hardy", Mail = "thardy@somecompany.com", ImageSource = new BitmapImage(new Uri("../../../../Images/thardy.png", UriKind.Relative)) },
                new PersonMentionItem() { Name = "Anabela Domingues", Mail = "adomingues@somecompany.com", ImageSource = new BitmapImage(new Uri("../../../../Images/adomingues.png", UriKind.Relative)) }
            };

        public void SetupMentionProvider()
        {
            PersonMentionProvider personMentionProvider = new PersonMentionProvider();
            personMentionProvider.ItemsSource = personMentionItems;

            this.radRichTextBox.MentionContext.Providers.Add(personMentionProvider);
        }               
        // << radrichtextbox-features-mentions-block_2-cs

        // >> radrichtextbox-features-mentions-block_4-cs
        public class OrganizationInfo : INotifyPropertyChanged
        {
            private string name;
            private string abbreviation;

            public string Name
            {
                get
                {
                    return this.name;
                }
                set
                {
                    if (this.name != value)
                    {
                        this.name = value;
                        this.OnPropertyChanged("Name");
                    }
                }
            }

            public string Abbreviation
            {
                get
                {
                    return this.abbreviation;
                }
                set
                {
                    if (this.abbreviation != value)
                    {
                        this.abbreviation = value;
                        this.OnPropertyChanged("Abbreviation");
                    }
                }
            }

            /// <summary>
            /// Occurs when a property value changes.
            /// </summary>
            public event PropertyChangedEventHandler PropertyChanged;

            private void OnPropertyChanged(string propertyName)
            {
                if (this.PropertyChanged != null)
                {
                    this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
            }
        }
        // << radrichtextbox-features-mentions-block_4-cs

        // >> radrichtextbox-features-mentions-block_6-cs
        public class OrganizationMentionProvider : MentionProviderBase<OrganizationInfo>
        {
            public override bool DetermineItemVisibility(OrganizationInfo item, string currentMentionText)
            {
                if (string.IsNullOrEmpty(currentMentionText))
                {
                    return true;
                }
                else if (item == null || string.IsNullOrEmpty(item.Name))
                {
                    return false;
                }
                else
                {
                    string text = currentMentionText.ToUpperInvariant();
                    return item.Name.ToUpperInvariant().Contains(text) ||
                        item.Abbreviation.ToUpperInvariant().StartsWith(text);
                }
            }

            public override void InsertItem(RadDocument document, OrganizationInfo item)
            {
                if (item != null)
                {
                    RadDocumentEditor editor = new RadDocumentEditor(document);
                    editor.Insert(item.Name);
                }
            }
        }
        // << radrichtextbox-features-mentions-block_6-cs

        public void SetupMentions1()
        {
            // >> radrichtextbox-features-mentions-block_8-cs
            string organizationDataTemplateXaml = @" <DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                                                            xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' 
                                                            xmlns:local='clr-namespace:MentionsExample' 
                                                            DataType='{x:Type local:OrganizationInfo}'>
                                                        <StackPanel Orientation='Vertical' VerticalAlignment='Center' Margin='10 0 0 0'>
                                                            <TextBlock FontSize='12' FontWeight='Bold' Text='{Binding Name}'/>
                                                            <TextBlock Text='({Binding Abbreviation})' FontSize='12'/>
                                                        </StackPanel>
                                                </DataTemplate>";

            DataTemplate template = (DataTemplate)XamlReader.Load(XmlReader.Create(new StringReader(organizationDataTemplateXaml)));
            // << radrichtextbox-features-mentions-block_8-cs

            // >> radrichtextbox-features-mentions-block_10-cs
            OrganizationMentionProvider organizationMentionProvider = new OrganizationMentionProvider();
            organizationMentionProvider.MentionCharacter = '#';

            List<OrganizationInfo> organizations = new List<OrganizationInfo>() {
                new OrganizationInfo(){ Name="United Nations Organization" , Abbreviation="UN"},
                new OrganizationInfo(){ Name="United Nations Children’s Fund" , Abbreviation="UNICEF"},
                new OrganizationInfo(){ Name="World Health Organization" , Abbreviation="WHO"},
                new OrganizationInfo(){ Name="United Nations Education Scientific & Cultural Organization" , Abbreviation="UNESCO"},
                new OrganizationInfo(){ Name="World Wide Fund for Nature" , Abbreviation="WWF"}
            };

            organizationMentionProvider.ItemsSource = organizations;
            this.radRichTextBox.MentionContext.Providers.Add(organizationMentionProvider);

            this.radRichTextBox.MentionContext.Templates.Add(template);
            // << radrichtextbox-features-mentions-block_10-cs

            // >> radrichtextbox-features-mentions-block_13-cs
            PersonMentionProvider personMentionProvider = new PersonMentionProvider();
            personMentionProvider.MentionCharacter = '#';
            // << radrichtextbox-features-mentions-block_13-cs
        }

        // >> radrichtextbox-features-mentions-block_15-cs
        public class CustomPersonMentionProvider : PersonMentionProvider
        {
            public override void InsertItem(RadDocument document, PersonMentionItem item)
            {
                if (item != null)
                {
                    RadDocumentEditor editor = new RadDocumentEditor(document);
                    editor.Insert(item.Name);
                }
            }
        }
        // << radrichtextbox-features-mentions-block_15-cs        
    }
}

namespace DummyNamespace1
{
    // >> radrichtextbox-features-mentions-block_17-cs
    public class CustomPersonMentionProvider : PersonMentionProvider
    {
        public override bool DetermineItemVisibility(PersonMentionItem item, string currentMentionText)
        {
            if (string.IsNullOrEmpty(currentMentionText))
            {
                return true;
            }
            else if (item == null || string.IsNullOrEmpty(item.Name))
            {
                return false;
            }
            else
            {
                return item.Name.ToUpperInvariant().StartsWith(currentMentionText.ToUpperInvariant());
            }
        }
    }
    // << radrichtextbox-features-mentions-block_17-cs
}