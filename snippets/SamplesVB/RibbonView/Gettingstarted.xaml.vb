Imports System
Imports System.Windows
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class Gettingstarted
        Inherits Window
        Private appIconStringPath As String

        Public Sub New()
            Me.InitializeComponent()

            ' >> radribbonview-gettingstarted-block_4-vb
            Dim ribbonView As RadRibbonView = New RadRibbonView()
            ribbonView.Items.Add(New RadRibbonTab() With {
                .Header = "Home"
            })
            ribbonView.Items.Add(New RadRibbonTab() With {
                .Header = "View"
            })
            ribbonView.Items.Add(New RadRibbonTab() With {
                .Header = "Insert"
            })
            ribbonView.Items.Add(New RadRibbonTab() With {
                .Header = "References"
            })
            ' << radribbonview-gettingstarted-block_4-vb

            ' >> radribbonview-gettingstarted-block_9-vb
            Dim ribbonView1 As RadRibbonView = New RadRibbonView()
            ribbonView1.ApplicationButtonImageSource = New BitmapImage(New Uri(appIconStringPath))
            ' << radribbonview-gettingstarted-block_9-vb
        End Sub


    End Class
End Namespace
