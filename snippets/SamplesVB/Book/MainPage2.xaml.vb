Imports System.Windows.Controls
Imports Telerik.Windows.Controls

Namespace SamplesCS.Book
    ''' <summary>
    ''' Interaction logic for MainPage2.xaml
    ''' </summary>
    ' >> radbook-features-events-block_2-vb
    Public Partial Class MainPage2
        Inherits UserControl
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private Sub RadBook_FoldActivated(sender As Object, e As FoldEventArgs)
            Dim position = e.Position
        End Sub
        Private Sub RadBook1_FoldDeactivated(sender As Object, e As FoldEventArgs)
        End Sub
        Private Sub RadBook1_PageChanged(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)
            Dim currentPage As Integer = Me.radBook1.RightPageIndex
        End Sub
        Private Sub RadBook1_PageFlipEnded(sender As Object, e As PageFlipEventArgs)
            Dim flippedPage = e.Page
        End Sub
        Private Sub RadBook1_PageFlipStarted(sender As Object, e As PageFlipEventArgs)
            Dim flippedPage = e.Page
        End Sub
        Private Sub RadBook1_PreviewPageFlipStarted(sender As Object, e As PageFlipEventArgs)
            Dim flippedPage = e.Page
            e.Handled = True 'if the page flip should stop
        End Sub
    End Class
    ' << radbook-features-events-block_2-vb
End Namespace
