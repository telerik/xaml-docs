Imports System.Windows
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesSuggestedActions
        Inherits Window
        ' >> radchat-features-suggested-actions-example_1_adding_suggestedaction-vb

        Private currentAuthor As Author
        Private otherAuthor As Author

        Public Sub New()
            Me.InitializeComponent()

            currentAuthor = New Author("1") With {
                .Name = "Peter"
            }
            otherAuthor = New Author("2") With {
                .Name = "Steven"
            }
            Me.chat.CurrentAuthor = currentAuthor

            Dim textMessage = New TextMessage(currentAuthor, "Hello", "sent")
            textMessage.InlineViewModel.StatusVisibility = Visibility.Visible

            Me.chat.AddMessage(textMessage)

            Me.chat.SuggestedActions.Add(New SuggestedAction("Hi, there!"))
        End Sub
        ' << radchat-features-suggested-actions-example_1_adding_suggestedaction-vb

        ' >> radchat-features-suggested-actions-example_2_handling_the_suggestedactionreported_event-vb

        Private Sub Chat_SuggestedActionReported(sender As Object, e As SuggestedActionsEventArgs)
            If Equals(e.Text, "Hi, there!") Then
                e.CloseAfterReport = False
                e.PostResultInline = False

                Me.chat.AddMessage(otherAuthor, e.Text)
            End If
        End Sub
        ' << radchat-features-suggested-actions-example_2_handling_the_suggestedactionreported_event-vb
    End Class
End Namespace
