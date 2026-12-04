Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.TabControl

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class FeaturesPinandclose
        Inherits Window
        Private myRadTabItem As RadTabItem = New RadTabItem() With {
            .Header = "My Tab Item",
            .Content = "My Tab Item Content"
        }
        Public Sub New()
            Me.InitializeComponent()
            ' >> radtabcontrol-features-pinandclose-block_4-vb
            TabItemCommands.TogglePin.Execute(Nothing, myRadTabItem)
            ' << radtabcontrol-features-pinandclose-block_4-vb

            ' >> radtabcontrol-features-pinandclose-block_5-vb
            TabItemCommands.Close.Execute(Nothing, myRadTabItem)
            ' << radtabcontrol-features-pinandclose-block_5-vb
        End Sub



    End Class
End Namespace
