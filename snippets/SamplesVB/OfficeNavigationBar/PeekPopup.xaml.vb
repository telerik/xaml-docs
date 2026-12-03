Imports System.Windows
Imports Telerik.Windows.Controls.OfficeNavigationBar

Namespace WpfApplication.SamplesCS.OfficeNavigationBar
    Public Partial Class PeekPopup
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Method()
            ' >> radofficenavigationbar-peek-popup-block_2-vb
            Me.radOfficeNavigationBar.IsPeekPopupEnabled = True
            ' << radofficenavigationbar-peek-popup-block_2-vb
        End Sub

        ' >> radofficenavigationbar-peek-popup-block_7-vb
        Private Sub radOfficeNavigationBar_PeekPopupOpening(sender As Object, e As PeekPopupOpeningEventArgs)
            If Equals(e.OfficeNavigationBarItem.Content.ToString(), "Mail") Then
                e.Cancel = True
            End If
        End Sub
        ' << radofficenavigationbar-peek-popup-block_7-vb

    End Class
End Namespace
