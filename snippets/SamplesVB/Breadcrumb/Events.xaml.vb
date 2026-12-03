Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Breadcrumb
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radbreadcrumb-events-currentitemchanged_event_handler-vb
        Private Sub RadBreadcrumb_CurrentItemChanged(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)
            Dim breadcrumb = CType(sender, RadBreadcrumb)
            Dim currentItem = breadcrumb.CurrentItem
        End Sub
        ' << radbreadcrumb-events-currentitemchanged_event_handler-vb
    End Class
End Namespace
