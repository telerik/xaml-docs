Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadialMenu
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radradialmenu-getting-started-block_3-vb
            Dim radialMenu = New RadRadialMenu()

            radialMenu.Items.Add(New RadRadialMenuItem() With {
                .Header = "Item 1"
            })
            radialMenu.Items.Add(New RadRadialMenuItem() With {
                .Header = "Item 2"
            })
            radialMenu.Items.Add(New RadRadialMenuItem() With {
                .Header = "Item 3"
            })
            ' << radradialmenu-getting-started-block_3-vb
        End Sub



    End Class
End Namespace
