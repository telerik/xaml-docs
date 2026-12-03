Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadialMenu
    Public Partial Class EventsOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radradialmenu-events-overview-block_1-vb
        Private Sub RadRadialMenu_Navigating(sender As Object, e As RadialMenuNavigatingEventArgs)
            ' Auto-size menu items only when they are more than 2
            If e.MenuItemTarget IsNot Nothing AndAlso e.MenuItemTarget.ChildItems.Count <= 2 Then
                e.AutoSizeMenuItems = False
            End If
        End Sub
        ' << radradialmenu-events-overview-block_1-vb

    End Class
End Namespace
