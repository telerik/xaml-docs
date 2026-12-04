Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.ContextMenu
    Public Partial Class FeaturesPlacement
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Class Default_Cs
            Private Sub InitializeComponent()
            End Sub
            Private radContextMenu As RadContextMenu = New RadContextMenu()
            Private InputBox As TextBox = New TextBox()

            ' >> radcontextmenu-features-placement-block_3-vb
            Public Sub New()
                InitializeComponent()
                radContextMenu.PlacementTarget = InputBox
                radContextMenu.IsOpen = True
            End Sub
            ' << radcontextmenu-features-placement-block_3-vb
        End Class
    End Class
End Namespace
