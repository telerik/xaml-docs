Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.RadialMenu
    Public Partial Class FeaturesContextmenu
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private textBox1 As TextBox = New TextBox()

        Private Sub ShowHideRadialContextMenu()
            ' >> radradialmenu-features-contextmenu-block_4-vb
            'show the RadialContextMenu
            RadialMenuCommands.Show.Execute(Nothing, textBox1)

            'hide the RadialContextMenu
            RadialMenuCommands.Hide.Execute(Nothing, textBox1)
            ' << radradialmenu-features-contextmenu-block_4-vb
        End Sub

    End Class
End Namespace
