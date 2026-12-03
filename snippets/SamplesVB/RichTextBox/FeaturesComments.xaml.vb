Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Documents.UI

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesComments
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radrichtextbox-features-comments-block_2-vb
        Private Sub RadRichTexBox_CommentShowing(sender As Object, e As CommentShowingEventArgs)
            If Equals(e.Comment.Author, "Boss") Then
                e.AppearanceSettings.BorderBrush = New SolidColorBrush(Colors.Red)
                e.AppearanceSettings.BackgroundBrush = New SolidColorBrush(Colors.Orange)
                e.AppearanceSettings.HighlightColor = Colors.Orange
            Else
                e.AppearanceSettings.BorderBrush = New SolidColorBrush(Colors.Green)
                e.AppearanceSettings.BackgroundBrush = New SolidColorBrush(Colors.LightGray)
                e.AppearanceSettings.HighlightColor = Colors.LightGray
            End If
        End Sub
        ' << radrichtextbox-features-comments-block_2-vb

    End Class
End Namespace
