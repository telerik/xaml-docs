Imports Telerik.Windows.Controls
Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports Telerik.Windows.Documents.UI.Mentions
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Documents.Model
Imports System.IO
Imports System.Xml

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesMentions
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radrichtextbox-features-mentions-block_3-vb
        Private personMentionItems As List(Of PersonMentionItem) = New List(Of PersonMentionItem)() From {
                New PersonMentionItem() With {
                .Name = "Maria Anders",
                .Mail = "manders@somecompany.com",
                .ImageSource = New BitmapImage(New Uri("../../../../Images/manders.png", UriKind.Relative))
            },
                New PersonMentionItem() With {
                .Name = "Antonio Taquería",
                .Mail = "ataqueria@somecompany.com",
                .ImageSource = New BitmapImage(New Uri("../../../../Images/ataqueria.png", UriKind.Relative))
            },
                New PersonMentionItem() With {
                .Name = "Thomas Hardy",
                .Mail = "thardy@somecompany.com",
                .ImageSource = New BitmapImage(New Uri("../../../../Images/thardy.png", UriKind.Relative))
            },
                New PersonMentionItem() With {
                .Name = "Anabela Domingues",
                .Mail = "adomingues@somecompany.com",
                .ImageSource = New BitmapImage(New Uri("../../../../Images/adomingues.png", UriKind.Relative))
            }
            }

        Public Sub SetupMentionProvider()
            Dim personMentionProvider As PersonMentionProvider = New PersonMentionProvider()
            personMentionProvider.ItemsSource = personMentionItems

            Me.radRichTextBox.MentionContext.Providers.Add(personMentionProvider)
        End Sub
        ' << radrichtextbox-features-mentions-block_3-vb

        ' >> radrichtextbox-features-mentions-block_5-vb
        Public Class OrganizationInfo
            Implements INotifyPropertyChanged
            Private nameField As String
            Private abbreviationField As String

            Public Property Name As String
                Get
                    Return nameField
                End Get
                Set(value As String)
                    If Not Equals(nameField, value) Then
                        nameField = value
                        OnPropertyChanged("Name")
                    End If
                End Set
            End Property

            Public Property Abbreviation As String
                Get
                    Return abbreviationField
                End Get
                Set(value As String)
                    If Not Equals(abbreviationField, value) Then
                        abbreviationField = value
                        OnPropertyChanged("Abbreviation")
                    End If
                End Set
            End Property

            ''' <summary>
            ''' Occurs when a property value changes.
            ''' </summary>
            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            Private Sub OnPropertyChanged(propertyName As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
            End Sub
        End Class
        ' << radrichtextbox-features-mentions-block_5-vb

        ' >> radrichtextbox-features-mentions-block_7-vb
        Public Class OrganizationMentionProvider
            Inherits MentionProviderBase(Of OrganizationInfo)
            Public Overrides Function DetermineItemVisibility(item As OrganizationInfo, currentMentionText As String) As Boolean
                If String.IsNullOrEmpty(currentMentionText) Then
                    Return True
                ElseIf item Is Nothing OrElse String.IsNullOrEmpty(item.Name) Then
                    Return False
                Else
                    Dim text As String = currentMentionText.ToUpperInvariant()
                    Return item.Name.ToUpperInvariant().Contains(text) OrElse item.Abbreviation.ToUpperInvariant().StartsWith(text)
                End If
            End Function

            Public Overrides Sub InsertItem(document As RadDocument, item As OrganizationInfo)
                If item IsNot Nothing Then
                    Dim editor As RadDocumentEditor = New RadDocumentEditor(document)
                    editor.Insert(item.Name)
                End If
            End Sub
        End Class
        ' << radrichtextbox-features-mentions-block_7-vb

        Public Sub SetupMentions1()
            ' >> radrichtextbox-features-mentions-block_9-vb
            Dim organizationDataTemplateXaml = " <DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                                                            xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' 
                                                            xmlns:local='clr-namespace:MentionsExample' 
                                                            DataType='{x:Type local:OrganizationInfo}'>
                                                        <StackPanel Orientation='Vertical' VerticalAlignment='Center' Margin='10 0 0 0'>
                                                            <TextBlock FontSize='12' FontWeight='Bold' Text='{Binding Name}'/>
                                                            <TextBlock Text='({Binding Abbreviation})' FontSize='12'/>
                                                        </StackPanel>
                                                </DataTemplate>"

            Dim template As DataTemplate = CType(XamlReader.Load(XmlReader.Create(New StringReader(organizationDataTemplateXaml))), DataTemplate)
            ' << radrichtextbox-features-mentions-block_9-vb

            ' >> radrichtextbox-features-mentions-block_11-vb
            Dim organizationMentionProvider As OrganizationMentionProvider = New OrganizationMentionProvider()
            organizationMentionProvider.MentionCharacter = "#"c

            Dim organizations As List(Of OrganizationInfo) = New List(Of OrganizationInfo)() From {
                New OrganizationInfo() With {
                    .Name = "United Nations Organization",
                    .Abbreviation = "UN"
                },
                New OrganizationInfo() With {
                    .Name = "United Nations Children’s Fund",
                    .Abbreviation = "UNICEF"
                },
                New OrganizationInfo() With {
                    .Name = "World Health Organization",
                    .Abbreviation = "WHO"
                },
                New OrganizationInfo() With {
                    .Name = "United Nations Education Scientific & Cultural Organization",
                    .Abbreviation = "UNESCO"
                },
                New OrganizationInfo() With {
                    .Name = "World Wide Fund for Nature",
                    .Abbreviation = "WWF"
                }
            }

            organizationMentionProvider.ItemsSource = organizations
            Me.radRichTextBox.MentionContext.Providers.Add(organizationMentionProvider)

            Me.radRichTextBox.MentionContext.Templates.Add(template)
            ' << radrichtextbox-features-mentions-block_11-vb

            ' >> radrichtextbox-features-mentions-block_14-vb
            Dim personMentionProvider As PersonMentionProvider = New PersonMentionProvider()
            personMentionProvider.MentionCharacter = "#"c
            ' << radrichtextbox-features-mentions-block_14-vb
        End Sub

        ' >> radrichtextbox-features-mentions-block_16-vb
        Public Class CustomPersonMentionProvider
            Inherits PersonMentionProvider
            Public Overrides Sub InsertItem(document As RadDocument, item As PersonMentionItem)
                If item IsNot Nothing Then
                    Dim editor As RadDocumentEditor = New RadDocumentEditor(document)
                    editor.Insert(item.Name)
                End If
            End Sub
        End Class
        ' << radrichtextbox-features-mentions-block_16-vb        
    End Class
End Namespace

Namespace DummyNamespace1
    ' >> radrichtextbox-features-mentions-block_18-vb
    Public Class CustomPersonMentionProvider
        Inherits PersonMentionProvider
        Public Overrides Function DetermineItemVisibility(item As PersonMentionItem, currentMentionText As String) As Boolean
            If String.IsNullOrEmpty(currentMentionText) Then
                Return True
            ElseIf item Is Nothing OrElse String.IsNullOrEmpty(item.Name) Then
                Return False
            Else
                Return item.Name.ToUpperInvariant().StartsWith(currentMentionText.ToUpperInvariant())
            End If
        End Function
    End Class
    ' << radrichtextbox-features-mentions-block_18-vb
End Namespace
