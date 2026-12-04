Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Windows.Documents

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsHowToHyperlinkColumnClickEvent
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-columns-how-to-hyperlink-column-click-event-subscribe_to_click_event_in_gridviewhyperlinkcolumn-vb
        Public Sub SubscribeToHyperlinkClickEvent()
            [AddHandler](Hyperlink.ClickEvent, New RoutedEventHandler(AddressOf HyperlinkClicked))
        End Sub

        Private Sub HyperlinkClicked(sender As Object, e As RoutedEventArgs)
            Dim hyperLink As Hyperlink = TryCast(e.OriginalSource, Hyperlink)
            Call MessageBox.Show(hyperLink.NavigateUri.ToString())
        End Sub
        ' << radgridview-columns-how-to-hyperlink-column-click-event-subscribe_to_click_event_in_gridviewhyperlinkcolumn-vb

        ' >> radgridview-columns-how-to-hyperlink-column-click-event-handle_the_mouseleftbuttonup_event-vb
        Private Sub TextBlock_MouseLeftButtonUp(sender As Object, e As MouseButtonEventArgs)
            Dim teamName = TryCast(e.Source, TextBlock).Text
            MessageBox.Show(teamName)
        End Sub
        ' << radgridview-columns-how-to-hyperlink-column-click-event-handle_the_mouseleftbuttonup_event-vb
    End Class
End Namespace
