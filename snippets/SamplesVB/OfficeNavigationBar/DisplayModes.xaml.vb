Imports System.Windows

Namespace WpfApplication.SamplesCS.OfficeNavigationBar
    Public Partial Class DisplayModes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Method()
            ' >> radofficenavigationbar-display-modes-block_2-vb
            Me.radOfficeNavigationBar.IsInCompactMode = True
            ' << radofficenavigationbar-display-modes-block_2-vb
        End Sub

    End Class
End Namespace
