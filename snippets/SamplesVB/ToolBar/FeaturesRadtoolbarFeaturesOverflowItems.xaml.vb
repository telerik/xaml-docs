Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ToolBar
    Public Partial Class FeaturesRadtoolbarFeaturesOverflowItems
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radToolbar As RadToolBar

        ' >> radtoolbar-features-radtoolbar-features-overflow-items-block_4-vb
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            radToolbar.IsOverflowOpen = True
        End Sub
        ' << radtoolbar-features-radtoolbar-features-overflow-items-block_4-vb

        Private Sub Block5Wrapper()
            ' >> radtoolbar-features-radtoolbar-features-overflow-items-block_5-vb
            Dim element = radToolbar.OverflowItems(0)
            ' << radtoolbar-features-radtoolbar-features-overflow-items-block_5-vb
        End Sub

    End Class
End Namespace
