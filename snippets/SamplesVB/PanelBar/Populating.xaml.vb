Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.PanelBar
    Public Partial Class Populating
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpanelbar-populating-block_2-vb
            Dim myPanelBar As RadPanelBar = New RadPanelBar()
            Dim item1 As RadPanelBarItem = New RadPanelBarItem() With {
                .Header = "Item 1"
            }
            Dim item2 As RadPanelBarItem = New RadPanelBarItem() With {
                .Header = "Item 2"
            }
            Dim item3 As RadPanelBarItem = New RadPanelBarItem() With {
                .Header = "Item 3"
            }
            myPanelBar.Items.Add(item1)
            myPanelBar.Items.Add(item2)
            myPanelBar.Items.Add(item3)
            ' << radpanelbar-populating-block_2-vb
        End Sub



    End Class
End Namespace
