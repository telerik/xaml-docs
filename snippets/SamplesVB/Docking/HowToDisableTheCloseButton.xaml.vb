Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class HowToDisableTheCloseButton
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddocking-how-to-disable-the-close-button-block_3-vb
        Private Sub HideTheCloseButton()
            Me.radPane.CanUserClose = False
        End Sub
        ' << raddocking-how-to-disable-the-close-button-block_3-vb

        ' >> raddocking-how-to-disable-the-close-button-block_5-vb
        Private Sub radDocking_PreviewClose(sender As Object, e As Telerik.Windows.Controls.Docking.StateChangeEventArgs)
            e.Handled = True
        End Sub
        ' << raddocking-how-to-disable-the-close-button-block_5-vb
    End Class
End Namespace
