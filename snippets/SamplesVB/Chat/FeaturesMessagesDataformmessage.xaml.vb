Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.Generic
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Class Club
        Public Property Name As String
        Public Property StadiumCapacity As Integer
        Public Property Established As Date
    End Class

    Public Partial Class FeaturesMessagesDataformmessage
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private currentAuthor As Author = New Author("Author")
        Private chat As RadChat = New RadChat()

        Private Sub AddDataFormMessage()
            ' >> radchat-features-messages-dataformmessage-example_1_defining_a_dataformmessage-vb
            Dim chelsea As Club = New Club() With {
    .Name = "Chelsea",
    .StadiumCapacity = 42055,
    .Established = New DateTime(1905, 1, 1)
}

            Dim listProperties As List(Of String) = New List(Of String)()

            listProperties.Add("Name")
            listProperties.Add("StadiumCapacity")
            listProperties.Add("Established")

            Dim dataFormMessage As DataFormMessage = New DataFormMessage(MessageDisplayPosition.Inline, currentAuthor, chelsea, listProperties)
            chat.AddMessage(dataFormMessage)
            ' << radchat-features-messages-dataformmessage-example_1_defining_a_dataformmessage-vb
        End Sub
    End Class
End Namespace
