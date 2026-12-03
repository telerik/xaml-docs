Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Book
    Public Partial Class FeaturesEvents
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub RadBook_FoldActivated(sender As Object, e As FoldEventArgs)

        End Sub

        Private Sub RadBook1_FoldDeactivated(sender As Object, e As FoldEventArgs)

        End Sub

        Private Sub RadBook1_PageChanged(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)

        End Sub

        Private Sub RadBook1_PageFlipEnded(sender As Object, e As PageFlipEventArgs)

        End Sub

        Private Sub RadBook1_PageFlipStarted(sender As Object, e As PageFlipEventArgs)

        End Sub

        Private Sub RadBook1_PreviewPageFlipStarted(sender As Object, e As PageFlipEventArgs)

        End Sub
    End Class
End Namespace
